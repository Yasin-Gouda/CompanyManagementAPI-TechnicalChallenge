$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:DOTNET_ENVIRONMENT = 'Development'
function Invoke-Dotnet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed: $args (exit $LASTEXITCODE)" }
}
# Only unblock the known, trusted tool manifest from this downloaded package.
Unblock-File -LiteralPath '.config/dotnet-tools.json'
Invoke-Dotnet restore CompanyManagementAPI.csproj
Invoke-Dotnet tool restore
Invoke-Dotnet build CompanyManagementAPI.csproj --no-restore
Invoke-Dotnet tool run dotnet-ef migrations has-pending-model-changes --project CompanyManagementAPI.csproj --no-build
Invoke-Dotnet tool run dotnet-ef database update --project CompanyManagementAPI.csproj --no-build
Write-Host 'Database ready. Run: dotnet run --no-launch-profile --urls http://localhost:5182'
