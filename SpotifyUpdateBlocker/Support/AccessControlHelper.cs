using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.AccessControl;
using System.Security.Principal;

namespace SpotifyUpdateBlocker.Support;

[SupportedOSPlatform("windows")]
public static class AccessControlHelper
{
    private static readonly SecurityIdentifier EveryoneSid = new SecurityIdentifier(
        WellKnownSidType.WorldSid,
        null
    );

    private static readonly SecurityIdentifier BuiltInUsersSid = new SecurityIdentifier(
        WellKnownSidType.BuiltinUsersSid,
        null
    );

    private static readonly SecurityIdentifier AuthenticatedUsersSid = new SecurityIdentifier(
        WellKnownSidType.AuthenticatedUserSid,
        null
    );

    private static readonly SecurityIdentifier AdministratorsSid = new SecurityIdentifier(
        WellKnownSidType.BuiltinAdministratorsSid,
        null
    );

    private static readonly SecurityIdentifier SystemSid = new SecurityIdentifier(
        WellKnownSidType.LocalSystemSid,
        null
    );

    public static bool HasDenyFullControlForEveryone(string directoryPath)
    {
        var security = GetDirectorySecurity(directoryPath);
        var rules = security
            .GetAccessRules(true, true, typeof(SecurityIdentifier))
            .OfType<FileSystemAccessRule>();

        return rules.Any(IsDenyBlockRule);
    }

    public static void EnsureDenyFullControlForEveryone(string directoryPath)
    {
        var security = GetDirectorySecurity(directoryPath);
        var denyRule = BuildDenyRule();

        if (!HasRule(security, denyRule))
        {
            security.AddAccessRule(denyRule);
            new DirectoryInfo(directoryPath).SetAccessControl(security);
        }
    }

    public static bool RemoveDenyFullControlForEveryone(string directoryPath)
    {
        var security = GetDirectorySecurity(directoryPath);
        var removedAny = RemoveDenyRules(security);

        if (removedAny)
        {
            new DirectoryInfo(directoryPath).SetAccessControl(security);
        }

        return removedAny;
    }

    private static DirectorySecurity GetDirectorySecurity(string directoryPath)
    {
        var info = new DirectoryInfo(directoryPath);
        return info.GetAccessControl(AccessControlSections.All);
    }

    private static FileSystemAccessRule BuildDenyRule()
    {
        return new FileSystemAccessRule(
            EveryoneSid,
            FileSystemRights.FullControl,
            InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit,
            PropagationFlags.None,
            AccessControlType.Deny
        );
    }

    private static bool HasRule(DirectorySecurity security, FileSystemAccessRule rule)
    {
        var rules = security
            .GetAccessRules(true, true, typeof(SecurityIdentifier))
            .OfType<FileSystemAccessRule>();

        return rules.Any(existing =>
            existing.IdentityReference == rule.IdentityReference
            && existing.AccessControlType == rule.AccessControlType
            && existing.FileSystemRights.HasFlag(rule.FileSystemRights)
        );
    }

    private static bool RemoveDenyRules(DirectorySecurity security)
    {
        var removed = false;
        var currentUserSid = WindowsIdentity.GetCurrent().User;

        var rules = security
            .GetAccessRules(true, true, typeof(SecurityIdentifier))
            .OfType<FileSystemAccessRule>()
            .Where(r => r.AccessControlType == AccessControlType.Deny)
            .ToList();

        foreach (var rule in rules)
        {
            var sid = rule.IdentityReference as SecurityIdentifier;
            if (sid == null)
            {
                continue;
            }

            var isTargetSid =
                sid == EveryoneSid
                || sid == BuiltInUsersSid
                || sid == AuthenticatedUsersSid
                || sid == AdministratorsSid
                || sid == SystemSid
                || (currentUserSid != null && sid == currentUserSid);

            if (isTargetSid)
            {
                removed |= security.RemoveAccessRule(rule);
            }
        }

        return removed;
    }

    private static bool IsDenyBlockRule(FileSystemAccessRule rule)
    {
        if (rule.AccessControlType != AccessControlType.Deny)
        {
            return false;
        }

        // Treat folder as protected if common principals are denied write-like rights.
        var sid = rule.IdentityReference as SecurityIdentifier;
        if (sid == null)
        {
            return false;
        }

        var currentUserSid = WindowsIdentity.GetCurrent().User;

        var isTargetSid =
            sid == EveryoneSid
            || sid == BuiltInUsersSid
            || sid == AuthenticatedUsersSid
            || sid == AdministratorsSid
            || sid == SystemSid
            || (currentUserSid != null && sid == currentUserSid);

        if (!isTargetSid)
        {
            return false;
        }

        const FileSystemRights blockRights =
            FileSystemRights.FullControl
            | FileSystemRights.Modify
            | FileSystemRights.Write
            | FileSystemRights.WriteData
            | FileSystemRights.CreateDirectories
            | FileSystemRights.Delete
            | FileSystemRights.DeleteSubdirectoriesAndFiles
            | FileSystemRights.TakeOwnership;

        return (rule.FileSystemRights & blockRights) != 0;
    }
}
