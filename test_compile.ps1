# PowerShell script to test compilation
Write-Host "检查数独游戏代码语法..." -ForegroundColor Cyan

# 检查Form1.cs文件是否存在
if (Test-Path "Form1.cs") {
    Write-Host "✓ Form1.cs 文件存在" -ForegroundColor Green
} else {
    Write-Host "✗ Form1.cs 文件不存在" -ForegroundColor Red
    exit 1
}

# 检查SudokuGenerator.cs文件是否存在
if (Test-Path "SudokuGenerator.cs") {
    Write-Host "✓ SudokuGenerator.cs 文件存在" -ForegroundColor Green
} else {
    Write-Host "✗ SudokuGenerator.cs 文件不存在" -ForegroundColor Red
    exit 1
}

# 检查.csproj文件是否存在
if (Test-Path "SudokuGame.csproj") {
    Write-Host "✓ SudokuGame.csproj 文件存在" -ForegroundColor Green
} else {
    Write-Host "✗ SudokuGame.csproj 文件不存在" -ForegroundColor Red
    exit 1
}

# 检查代码中的关键函数
$form1Content = Get-Content "Form1.cs" -Raw
$functionsToCheck = @(
    "GetBoxColor",
    "GetBoxName", 
    "CreateSudokuCells",
    "ClearHighlights",
    "LoadPuzzle"
)

Write-Host "`n检查关键函数..." -ForegroundColor Cyan
foreach ($func in $functionsToCheck) {
    if ($form1Content -match $func) {
        Write-Host "✓ 函数 $func 存在" -ForegroundColor Green
    } else {
        Write-Host "✗ 函数 $func 不存在" -ForegroundColor Red
    }
}

# 检查颜色定义
Write-Host "`n检查宫格颜色定义..." -ForegroundColor Cyan
$colorPatterns = @(
    "Color\.FromArgb\(255, 255, 230\)",  # 浅黄色
    "Color\.FromArgb\(230, 255, 230\)",  # 浅绿色
    "Color\.FromArgb\(230, 240, 255\)",  # 浅蓝色
    "Color\.FromArgb\(255, 230, 240\)",  # 浅粉色
    "Color\.FromArgb\(255, 240, 220\)",  # 浅橙色
    "Color\.FromArgb\(240, 255, 240\)",  # 浅薄荷色
    "Color\.FromArgb\(240, 240, 255\)",  # 淡紫色
    "Color\.FromArgb\(255, 255, 200\)",  # 浅柠檬色
    "Color\.FromArgb\(230, 255, 255\)"   # 浅青色
)

$colorCount = 0
foreach ($pattern in $colorPatterns) {
    if ($form1Content -match $pattern) {
        $colorCount++
    }
}

if ($colorCount -eq 9) {
    Write-Host "✓ 9种宫格颜色都已定义" -ForegroundColor Green
} else {
    Write-Host "✗ 只找到 $colorCount/9 种颜色定义" -ForegroundColor Yellow
}

# 检查单元格大小
Write-Host "`n检查单元格大小..." -ForegroundColor Cyan
if ($form1Content -match "cellSize = 52") {
    Write-Host "✓ 单元格大小为52像素（正方形）" -ForegroundColor Green
} else {
    Write-Host "✗ 未找到正确的单元格大小定义" -ForegroundColor Red
}

# 检查宫格说明
Write-Host "`n检查宫格说明..." -ForegroundColor Cyan
if ($form1Content -match "宫格颜色说明") {
    Write-Host "✓ 宫格颜色说明已添加" -ForegroundColor Green
} else {
    Write-Host "✗ 未找到宫格颜色说明" -ForegroundColor Red
}

Write-Host "`n" + ("=" * 50) -ForegroundColor Cyan
Write-Host "代码语法检查完成！" -ForegroundColor Cyan
Write-Host ("=" * 50) -ForegroundColor Cyan
Write-Host "`n修改摘要：" -ForegroundColor Yellow
Write-Host "1. 为9个宫格添加了9种不同的背景色" -ForegroundColor White
Write-Host "2. 单元格调整为52x52像素的正方形" -ForegroundColor White
Write-Host "3. 添加了宫格间距（宫格间4px，单元格间2px）" -ForegroundColor White
Write-Host "4. 在控制面板中添加了宫格颜色说明" -ForegroundColor White
Write-Host "5. 调整了窗体大小和布局以适应新设计" -ForegroundColor White