# التحقق من البيانات بعد إعادة تشغيل السيرفر
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Verify Data After Restart" -ForegroundColor Yellow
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
        
        # تحويل الأمر لـ RESP protocol
        $parts = $Command -split ' '
        $respCommand = "*$($parts.Length)`r`n"
        foreach ($part in $parts) {
            $respCommand += "`$$($part.Length)`r`n$part`r`n"
        }
        
        # إرسال الأمر
        $bytes = $encoding.GetBytes($respCommand)
        $stream.Write($bytes, 0, $bytes.Length)
        $stream.Flush()
        
        # قراءة الاستجابة
        $buffer = New-Object byte[] 4096
        $bytesRead = $stream.Read($buffer, 0, $buffer.Length)
        $response = $encoding.GetString($buffer, 0, $bytesRead).Trim()
        
        $stream.Close()
        $client.Close()
        
        return $response
    }
    catch {
        Write-Host "  ❌ Error: $_" -ForegroundColor Red
        return $null
    }
}

$tests = 0
$passed = 0
$failed = 0

function Test-Command {
    param(
        [string]$Command,
        [string]$ExpectedPattern,
        [string]$Description
    )
    
    $script:tests++
    Write-Host "`n[$script:tests] $Description" -ForegroundColor Cyan
    Write-Host "  Command: $Command" -ForegroundColor Gray
    
    $result = Send-RedisCommand $Command
    Write-Host "  Result: $result" -ForegroundColor Gray
    
    if ($result -like "*$ExpectedPattern*" -or $result -eq $ExpectedPattern) {
        Write-Host "  ✅ PASS" -ForegroundColor Green
        $script:passed++
        return $true
    } else {
        Write-Host "  ❌ FAIL - Expected: $ExpectedPattern" -ForegroundColor Red
        $script:failed++
        return $false
    }
}

Write-Host "`n🔍 التحقق من البيانات المحفوظة..." -ForegroundColor Yellow

# Test String values
Test-Command "GET user:1" "Ahmed" "String: user:1"
Test-Command "GET user:2" "Mohamed" "String: user:2"
Test-Command "GET counter" "100" "String: counter"

# Test TTL (should be between 0-60 seconds)
$ttl = Send-RedisCommand "TTL session:abc"
Write-Host "`n[$($tests+1)] String with TTL: session:abc" -ForegroundColor Cyan
Write-Host "  Command: TTL session:abc" -ForegroundColor Gray
Write-Host "  Result: $ttl" -ForegroundColor Gray
$tests++
if ($ttl -match '\d+' -and [int]$Matches[0] -gt 0) {
    Write-Host "  ✅ PASS - TTL preserved: $($Matches[0]) seconds" -ForegroundColor Green
    $passed++
} else {
    Write-Host "  ⚠️  WARNING - TTL might be expired or not preserved" -ForegroundColor Yellow
    $failed++
}

# Test Hash
Test-Command "HGET product:1 name" "Laptop" "Hash: product:1 name"
Test-Command "HGET product:1 price" "5000" "Hash: product:1 price"
Test-Command "HGET product:1 stock" "50" "Hash: product:1 stock"

# Test List
Test-Command "LLEN orders" "3" "List: orders length"
Test-Command "LINDEX orders 0" "order3" "List: orders first item"

# Test Set
Test-Command "SCARD tags" "3" "Set: tags size"
Test-Command "SISMEMBER tags tech" "1" "Set: tags contains 'tech'"

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "  Test Results" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Total Tests: $tests" -ForegroundColor White
Write-Host "  ✅ Passed: $passed" -ForegroundColor Green
Write-Host "  ❌ Failed: $failed" -ForegroundColor Red

if ($failed -eq 0) {
    Write-Host "`n🎉 جميع الاختبارات نجحت! البيانات محفوظة بشكل صحيح." -ForegroundColor Green
} else {
    Write-Host "`n⚠️  بعض الاختبارات فشلت. راجع النتائج أعلاه." -ForegroundColor Yellow
}

Write-Host "========================================" -ForegroundColor Cyan
