dotnet publish `
  -c Release `
  -f net10.0 `
  -r win-x64 `
  --no-self-contained `
  /p:PublishSingleFile=true `
  /p:PublishReadyToRun=true `
  /p:PublishDir=bin\Release\net10.0\publish\win-x64\FD\

dotnet publish `
  -c Release `
  -f net10.0 `
  -r win-x64 `
  --self-contained `
  /p:PublishSingleFile=true `
  /p:PublishReadyToRun=true `
  /p:PublishTrimmed=true `
  /p:PublishDir=bin\Release\net10.0\publish\win-x64\SC\
