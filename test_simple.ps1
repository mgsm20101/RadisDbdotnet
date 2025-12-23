# ط§ط®طھط¨ط§ط± ط´ط§ظ…ظ„ ظ„ظ€ Persistence ظˆ Auto-Recovery
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  RadisDB Persistence Test" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan

function Send-RedisCommand {
    param(
        [string]$Command,
        [int]$Port = 6380
    )
    
    try {
        $client = New-Object System.Net.Sockets.TcpClient("127.0.0.1", $Port)
        $stream = $client.GetStream()
        $encoding = [System.Text.Encoding]::UTF8
        
        # طھط­ظˆظٹظ„ ط§ظ„ط£ظ…ط± ظ„ظ€ RESP protocol
        $parts = $Command -split ' '
        $respCommand = "*$($parts.Length)`r`n"
        foreach ($part in $parts) {
            $respCommand += "`$$($part.Length)`r`n$part`r`n"
        }
        
        # ط¥ط±ط³ط§ظ„ ط§ظ„ط£ظ…ط±
        $bytes = $encoding.GetBytes($respCommand)
        $stream.Write($bytes, 0, $bytes.Length)
        $stream.Flush()
        
        # ظ‚ط±ط§ط،ط© ط§ظ„ط§ط³طھط¬ط§ط¨ط©
        $buffer = New-Object byte[] 4096
        $bytesRead = $stream.Read($buffer, 0, $buffer.Length)
        $response = $encoding.GetString($buffer, 0, $bytesRead).Trim()
        
        $stream.Close()
        $client.Close()
        
        Write-Host "  $Command -> $response" -ForegroundColor Gray
        return $response
    }
    catch {
        Write-Host "  â‌Œ Error: $_" -ForegroundColor Red
        return $null
    }
}

Write-Host "`n[1] ط§ط®طھط¨ط§ط± ط§ظ„ط§طھطµط§ظ„..." -ForegroundColor Green
$ping = Send-RedisCommand "PING"
if ($ping -like "*PONG*") {
    Write-Host "  âœ… ط§ظ„ط³ظٹط±ظپط± ظٹط¹ظ…ظ„ ط¨ط´ظƒظ„ طµط­ظٹط­" -ForegroundColor Green
} else {
    Write-Host "  â‌Œ ظپط´ظ„ ط§ظ„ط§طھطµط§ظ„ ط¨ط§ظ„ط³ظٹط±ظپط±" -ForegroundColor Red
    exit 1
}

Write-Host "`n[2] ط¥ط¶ط§ظپط© String values..." -ForegroundColor Green
Send-RedisCommand "SET user:1 Ahmed"
Send-RedisCommand "SET user:2 Mohamed"
Send-RedisCommand "SET counter 100"

Write-Host "`n[3] ط¥ط¶ط§ظپط© String ظ…ط¹ TTL (60 ط«ط§ظ†ظٹط©)..." -ForegroundColor Green
Send-RedisCommand "SET session:abc token123"
Send-RedisCommand "EXPIRE session:abc 60"

Write-Host "`n[4] ط¥ط¶ط§ظپط© Hash..." -ForegroundColor Green
Send-RedisCommand "HSET product:1 name Laptop"
Send-RedisCommand "HSET product:1 price 5000"
Send-RedisCommand "HSET product:1 stock 50"

Write-Host "`n[5] ط¥ط¶ط§ظپط© List..." -ForegroundColor Green
Send-RedisCommand "LPUSH orders order1"
Send-RedisCommand "LPUSH orders order2"
Send-RedisCommand "LPUSH orders order3"

Write-Host "`n[6] ط¥ط¶ط§ظپط© Set..." -ForegroundColor Green
Send-RedisCommand "SADD tags tech"
Send-RedisCommand "SADD tags programming"
Send-RedisCommand "SADD tags database"

Write-Host "`n[7] ط§ظ„طھط­ظ‚ظ‚ ظ…ظ† ط§ظ„ط¨ظٹط§ظ†ط§طھ..." -ForegroundColor Green
$user1 = Send-RedisCommand "GET user:1"
$counter = Send-RedisCommand "GET counter"
$ttl = Send-RedisCommand "TTL session:abc"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  âœ… طھظ… ط¥ط¶ط§ظپط© ط¬ظ…ظٹط¹ ط§ظ„ط¨ظٹط§ظ†ط§طھ ط¨ظ†ط¬ط§ط­!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

Write-Host "`nًں“‌ ط§ظ„ط®ط·ظˆط§طھ ط§ظ„طھط§ظ„ظٹط©:" -ForegroundColor Yellow
Write-Host "  1. ط£ظˆظ‚ظپ ط§ظ„ط³ظٹط±ظپط± (Ctrl+C)" -ForegroundColor White
Write-Host "  2. ط´ط؛ظ‘ظ„ ط§ظ„ط³ظٹط±ظپط± ظ…ط±ط© ط£ط®ط±ظ‰: .\run_server.bat" -ForegroundColor White
Write-Host "  3. ط´ط؛ظ‘ظ„: .\verify_data.ps1" -ForegroundColor White
