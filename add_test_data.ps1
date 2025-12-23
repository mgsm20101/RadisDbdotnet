# RadisDB Persistence Test
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  RadisDB Persistence Test" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan

function Send-RedisCommand {
    param(
        [string]$Command,
        [int]$Port = 6379
    )
    
    try {
        $client = New-Object System.Net.Sockets.TcpClient("127.0.0.1", $Port)
        $stream = $client.GetStream()
        $encoding = [System.Text.Encoding]::UTF8
        
        $parts = $Command -split ' '
        $respCommand = "*$($parts.Length)`r`n"
        foreach ($part in $parts) {
            $respCommand += "`$$($part.Length)`r`n$part`r`n"
        }
        
        $bytes = $encoding.GetBytes($respCommand)
        $stream.Write($bytes, 0, $bytes.Length)
        $stream.Flush()
        
        $buffer = New-Object byte[] 4096
        $bytesRead = $stream.Read($buffer, 0, $buffer.Length)
        $response = $encoding.GetString($buffer, 0, $bytesRead).Trim()
        
        $stream.Close()
        $client.Close()
        
        Write-Host "  $Command -> $response" -ForegroundColor Gray
        return $response
    }
    catch {
        Write-Host "  Error: $_" -ForegroundColor Red
        return $null
    }
}

Write-Host "`n[1] Testing connection..." -ForegroundColor Green
$ping = Send-RedisCommand "PING"
if ($ping -like "*PONG*") {
    Write-Host "  Server is running" -ForegroundColor Green
} else {
    Write-Host "  Failed to connect" -ForegroundColor Red
    exit 1
}

Write-Host "`n[2] Adding String values..." -ForegroundColor Green
Send-RedisCommand "SET user:1 Ahmed" | Out-Null
Send-RedisCommand "SET user:2 Mohamed" | Out-Null
Send-RedisCommand "SET counter 100" | Out-Null

Write-Host "`n[3] Adding String with TTL (60 seconds)..." -ForegroundColor Green
Send-RedisCommand "SET session:abc token123" | Out-Null
Send-RedisCommand "EXPIRE session:abc 60" | Out-Null

Write-Host "`n[4] Adding Hash..." -ForegroundColor Green
Send-RedisCommand "HSET product:1 name Laptop" | Out-Null
Send-RedisCommand "HSET product:1 price 5000" | Out-Null
Send-RedisCommand "HSET product:1 stock 50" | Out-Null

Write-Host "`n[5] Adding List..." -ForegroundColor Green
Send-RedisCommand "LPUSH orders order1" | Out-Null
Send-RedisCommand "LPUSH orders order2" | Out-Null
Send-RedisCommand "LPUSH orders order3" | Out-Null

Write-Host "`n[6] Adding Set..." -ForegroundColor Green
Send-RedisCommand "SADD tags tech" | Out-Null
Send-RedisCommand "SADD tags programming" | Out-Null
Send-RedisCommand "SADD tags database" | Out-Null

Write-Host "`n[7] Verifying data..." -ForegroundColor Green
$user1 = Send-RedisCommand "GET user:1"
$counter = Send-RedisCommand "GET counter"
$ttl = Send-RedisCommand "TTL session:abc"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Data added successfully!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

Write-Host "`nNext steps:" -ForegroundColor Yellow
Write-Host "  1. Stop the server (Ctrl+C)" -ForegroundColor White
Write-Host "  2. Restart: .\run_server.bat" -ForegroundColor White
Write-Host "  3. Verify: .\verify_data.ps1" -ForegroundColor White
