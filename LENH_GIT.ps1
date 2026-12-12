# Cach dung (chay trong thu muc goc repo, noi co file .sln):
#   Buoc 1: .\LENH_GIT.ps1          -> kiem thu, commit, push, in ma commit
#   Buoc 2: dien ma commit vao 2 bao cao Word, chep 2 file .docx vao docs\bao_cao_tuan\
#   Buoc 3: .\LENH_GIT.ps1 -Tag     -> commit bao cao, push, gan tag giua-ky
param([switch]$Tag)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

if (-not $Tag) {
    Write-Host '== Chay kiem thu =='
    dotnet test tests/BongRo.Tests
    if ($LASTEXITCODE -ne 0) { throw 'Kiem thu that bai, dung lai.' }

    Write-Host '== Kiem tra file nhay cam khong bi dua vao git =='
    $bad = git ls-files | Select-String -Pattern '(^|/)\.env$|appsettings(\.Development)?\.json$'
    if ($bad) { throw "File nhay cam dang duoc git theo doi: $bad" }

    git add -A
    git commit -m "docs: bang chung, 29 ca kiem thu, truy vet giua ky"
    git push origin master
    $h = git rev-parse --short HEAD
    Write-Host ''
    Write-Host "Ma commit de dien vao bao cao (ma nguon va bang chung): $h" -ForegroundColor Green
}
else {
    git add -A
    git commit -m "docs: bao cao giua ky va bao cao tuan 9"
    git push origin master
    git tag -f giua-ky
    git push origin giua-ky --force
    Write-Host ('Da gan tag giua-ky tai commit ' + (git rev-parse --short HEAD)) -ForegroundColor Green
}
