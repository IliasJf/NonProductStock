# Checks the built NonProductStock.exe: password hashing, and (when SQL Server LocalDB is installed)
# signing in against a real database, including an old plain-text account and injection attempts.
# Usage (Windows PowerShell 5.1, after building Release):  powershell -File tests\SmokeTest.ps1
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
[void][Reflection.Assembly]::LoadFrom((Join-Path $root 'bin\Release\NonProductStock.exe'))
$script:failed = 0
function Check([string]$name, [bool]$ok) {
    if ($ok) { Write-Host "PASS $name" } else { Write-Host "FAIL $name"; $script:failed++ }
}

# --- Passwords --------------------------------------------------------------
$P = [NonProductStock.Passwords]
$hash = $P::Hash('Secret-123')
Check 'hash format pbkdf2$100000$salt$hash' ($hash -match '^pbkdf2\$100000\$[A-Za-z0-9+/=]{24}\$[A-Za-z0-9+/=]{44}$')
Check 'hash fits the 200-character column' ($hash.Length -le 200)
Check 'right password accepted' ($P::Verify('Secret-123', $hash))
Check 'wrong password refused' (-not $P::Verify('secret-123', $hash))
Check 'same password, different salt' ($hash -ne $P::Hash('Secret-123'))
Check 'standard PBKDF2-SHA256 (vector made with Python hashlib)' ($P::Verify('Lear-2022!', 'pbkdf2$100000$AAECAwQFBgcICQoLDA0ODw==$TmbntSEsvjjizLei5hpXTW7jOLGkJQH0Z2x+KY5uuLE='))
Check 'old plain-text password accepted once' ($P::Verify('stock2022', 'stock2022'))
Check 'plain text is marked for upgrade' ($P::NeedsUpgrade('stock2022'))
Check 'a current hash needs no upgrade' (-not $P::NeedsUpgrade($hash))
Check 'damaged hash refused, no crash' (-not $P::Verify('x', 'pbkdf2$100000$AAE=$###'))

# --- Database (SQL Server LocalDB) ---------------------------------------------
if (Get-Command sqllocaldb -ErrorAction SilentlyContinue) {
    & sqllocaldb start MSSQLLocalDB | Out-Null
    function Sql([string]$database, [string]$query) {
        $cnx = New-Object System.Data.SqlClient.SqlConnection "Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=$database;Integrated Security=True"
        $cnx.Open()
        try { $cmd = $cnx.CreateCommand(); $cmd.CommandText = $query; return $cmd.ExecuteScalar() } finally { $cnx.Close() }
    }
    Sql 'master' "IF DB_ID('NonProductManager') IS NOT NULL BEGIN ALTER DATABASE NonProductManager SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE NonProductManager; END" | Out-Null
    Sql 'master' 'CREATE DATABASE NonProductManager' | Out-Null
    $schema = (Get-Content (Join-Path $root 'NP_Manager.sql') -Raw) -replace '(?im)^\s*create database NonProductManager\s*$', '' -replace '(?im)^\s*use NonProductManager\s*$', ''
    Sql 'NonProductManager' $schema | Out-Null
    $A = [NonProductStock.Accounts]
    Check 'new database has no account (first-start window opens)' (-not $A::Any())

    # An account added by hand in SQL with a plain-text password, as the old README said.
    Sql 'NonProductManager' "INSERT INTO Users(username,password) VALUES('stock','stock2022')" | Out-Null
    Check 'plain-text account signs in' ($A::SignIn('stock', 'stock2022'))
    Check '...and its password is now stored as a hash' ((Sql 'NonProductManager' "SELECT password FROM Users WHERE username='stock'").StartsWith('pbkdf2$'))
    Check '...and still signs in afterwards' ($A::SignIn('stock', 'stock2022'))
    Check 'wrong password refused' (-not $A::SignIn('stock', 'stock2023'))
    Check "injection in the password refused" (-not $A::SignIn('stock', "' OR '1'='1"))
    Check "injection in the username refused" (-not $A::SignIn("' OR 1=1 --", 'x'))
    $A::SetPassword('stock', 'Nouveau-2026')
    Check 'changed password works, old one does not' (($A::SignIn('stock', 'Nouveau-2026')) -and -not ($A::SignIn('stock', 'stock2022')))
    $A::Create('admin', 'Admin-pass-2026')
    Check 'created account signs in' ($A::SignIn('admin', 'Admin-pass-2026'))
    $duplicate = $false; try { $A::Create('admin', 'another-pass') } catch { $duplicate = $true }
    Check 'duplicate username refused' $duplicate
}
else {
    Write-Host 'SKIP database checks: SQL Server LocalDB is not installed on this machine'
}

Write-Host ("RESULT: {0} failed" -f $script:failed)
if ($script:failed) { exit 1 }
