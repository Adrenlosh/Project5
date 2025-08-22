SET FRAMEWORK=net9.0
dotnet publish -r win-x64 -c Release -f %FRAMEWORK%
dotnet publish -r win-x86 -c Release -f %FRAMEWORK%
dotnet publish -r win-arm64 -c Release -f %FRAMEWORK%
dotnet publish -r linux-x64 -c Release -f %FRAMEWORK%
dotnet publish -r linux-arm64 -c Release -f %FRAMEWORK%
dotnet publish -r osx-x64 -c Release -f %FRAMEWORK%
dotnet publish -r osx-arm64 -c Release -f %FRAMEWORK%