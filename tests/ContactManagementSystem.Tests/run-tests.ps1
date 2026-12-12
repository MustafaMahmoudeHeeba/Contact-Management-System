$ErrorActionPreference = "Stop"

# Run this script from any directory.
$testProject = Join-Path $PSScriptRoot "ContactManagementSystem.Tests.fsproj"

Write-Host "Running Contact Management System tests..." -ForegroundColor Cyan
dotnet test $testProject

if ($LASTEXITCODE -ne 0) {
    Write-Host "Some tests failed." -ForegroundColor Red
    exit $LASTEXITCODE
}

Write-Host "All tests passed." -ForegroundColor Green
