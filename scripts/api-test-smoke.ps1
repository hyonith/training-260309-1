param(
    [ValidateSet("all", "products", "todos", "weather")]
    [string]$Scope = "all",

    [string]$BaseUrl = "http://localhost:5103",

    [string]$City = "Taipei",

    [switch]$EnsureRunning,

    [string]$ProjectPath = "./TodoApi/TodoApi.csproj"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function Write-Section {
    param([string]$Text)
    Write-Host "`n=== $Text ===" -ForegroundColor Cyan
}

function Test-Endpoint {
    param([string]$Url)

    try {
        Invoke-RestMethod -Method Get -Uri $Url -TimeoutSec 5 | Out-Null
        return $true
    }
    catch {
        return $false
    }
}

function Ensure-ApiRunning {
    param([string]$Url, [string]$Csproj)

    if (Test-Endpoint -Url "$Url/swagger/index.html") {
        Write-Host "API already running at $Url" -ForegroundColor Green
        return $null
    }

    if (-not $EnsureRunning) {
        throw "API is not reachable at $Url. Re-run with -EnsureRunning to auto-start the API."
    }

    Write-Host "Starting API project: $Csproj" -ForegroundColor Yellow

    $projectFullPath = Resolve-Path $Csproj
    $startInfo = Start-Process -FilePath "dotnet" -ArgumentList @("run", "--project", $projectFullPath) -PassThru

    $retry = 0
    while ($retry -lt 20) {
        Start-Sleep -Seconds 1
        if (Test-Endpoint -Url "$Url/swagger/index.html") {
            Write-Host "API started successfully at $Url" -ForegroundColor Green
            return $startInfo
        }
        $retry++
    }

    try { Stop-Process -Id $startInfo.Id -Force } catch { }
    throw "Failed to start API within timeout."
}

function Test-Products {
    param([string]$Url)

    $base = "$Url/api/Products"

    $createBody = @{
        name = "Smoke Product"
        description = "Created by smoke test"
        price = 199.5
        stock = 10
    } | ConvertTo-Json

    $created = Invoke-RestMethod -Method Post -Uri $base -ContentType "application/json" -Body $createBody
    $id = $created.id

    $read = Invoke-RestMethod -Method Get -Uri "$base/$id"

    $updateBody = @{
        name = "Smoke Product Updated"
        description = "Updated by smoke test"
        price = 299.9
        stock = 8
    } | ConvertTo-Json

    Invoke-RestMethod -Method Put -Uri "$base/$id" -ContentType "application/json" -Body $updateBody | Out-Null
    $updated = Invoke-RestMethod -Method Get -Uri "$base/$id"

    Invoke-RestMethod -Method Delete -Uri "$base/$id" | Out-Null

    return [PSCustomObject]@{
        Group = "products"
        Passed = $true
        Detail = "Create/Get/Update/Delete succeeded. id=$id; updatedName=$($updated.name)"
        Sample = [PSCustomObject]@{
            Created = $created
            Read = $read
            Updated = $updated
        }
    }
}

function Test-Todos {
    param([string]$Url)

    $base = "$Url/api/Todos"

    $createBody = @{
        title = "Smoke Todo"
        description = "Created by smoke test"
        isCompleted = $false
        dueDateUtc = "2026-03-10T00:00:00Z"
    } | ConvertTo-Json

    $created = Invoke-RestMethod -Method Post -Uri $base -ContentType "application/json" -Body $createBody
    $id = $created.id

    $read = Invoke-RestMethod -Method Get -Uri "$base/$id"

    $updateBody = @{
        title = "Smoke Todo Updated"
        description = "Updated by smoke test"
        isCompleted = $true
        dueDateUtc = "2026-03-11T00:00:00Z"
    } | ConvertTo-Json

    Invoke-RestMethod -Method Put -Uri "$base/$id" -ContentType "application/json" -Body $updateBody | Out-Null
    $updated = Invoke-RestMethod -Method Get -Uri "$base/$id"

    Invoke-RestMethod -Method Delete -Uri "$base/$id" | Out-Null

    return [PSCustomObject]@{
        Group = "todos"
        Passed = $true
        Detail = "Create/Get/Update/Delete succeeded. id=$id; updatedTitle=$($updated.title)"
        Sample = [PSCustomObject]@{
            Created = $created
            Read = $read
            Updated = $updated
        }
    }
}

function Test-Weather {
    param([string]$Url, [string]$CityName)

    $endpoint = "$Url/WeatherForecast/live?city=$([Uri]::EscapeDataString($CityName))"
    $result = Invoke-RestMethod -Method Get -Uri $endpoint

    if (-not $result.location -or -not $result.weatherDescription) {
        throw "Weather response shape is invalid."
    }

    return [PSCustomObject]@{
        Group = "weather"
        Passed = $true
        Detail = "Live weather endpoint succeeded for city=$CityName"
        Sample = $result
    }
}

$startedProcess = $null
$results = New-Object System.Collections.Generic.List[object]

try {
    Write-Section "API Smoke Test"
    $startedProcess = Ensure-ApiRunning -Url $BaseUrl -Csproj $ProjectPath

    $targetGroups = switch ($Scope) {
        "all" { @("products", "todos", "weather") }
        default { @($Scope) }
    }

    foreach ($group in $targetGroups) {
        try {
            $item = switch ($group) {
                "products" { Test-Products -Url $BaseUrl }
                "todos" { Test-Todos -Url $BaseUrl }
                "weather" { Test-Weather -Url $BaseUrl -CityName $City }
                default { throw "Unsupported group: $group" }
            }
            $results.Add($item)
            Write-Host "[PASS] $($item.Group): $($item.Detail)" -ForegroundColor Green
        }
        catch {
            $results.Add([PSCustomObject]@{
                Group = $group
                Passed = $false
                Detail = $_.Exception.Message
                Sample = $null
            })
            Write-Host "[FAIL] ${group}: $($_.Exception.Message)" -ForegroundColor Red
        }
    }

    Write-Section "Summary"
    $results | Select-Object Group, Passed, Detail | Format-Table -AutoSize

    $failed = @($results | Where-Object { -not $_.Passed }).Count
    if ($failed -gt 0) {
        throw "Smoke test completed with $failed failed group(s)."
    }

    Write-Host "All requested smoke tests passed." -ForegroundColor Green
}
finally {
    if ($startedProcess -and -not $startedProcess.HasExited) {
        Write-Host "Stopping auto-started API process (PID=$($startedProcess.Id))." -ForegroundColor Yellow
        try { Stop-Process -Id $startedProcess.Id -Force } catch { }
    }
}
