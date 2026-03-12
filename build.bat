@echo off
echo 正在编译数独游戏...

REM 设置 MSBuild 路径
set MSBUILD_PATH="C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"

if not exist %MSBUILD_PATH% (
    set MSBUILD_PATH="C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
)

if not exist %MSBUILD_PATH% (
    set MSBUILD_PATH="C:\Program Files (x86)\Microsoft Visual Studio\2017\Community\MSBuild\15.0\Bin\MSBuild.exe"
)

if not exist %MSBUILD_PATH% (
    echo 未找到 MSBuild，请检查 Visual Studio 安装路径
    pause
    exit /b 1
)

%MSBUILD_PATH% SudokuGame.csproj /p:Configuration=Release /p:Platform="Any CPU" /v:m

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ========================================
    echo 编译成功！
    echo ========================================
    echo 可执行文件位于: bin\Release\SudokuGame.exe
    echo.
    echo 要创建桌面快捷方式，请运行:
    echo powershell -ExecutionPolicy Bypass -File "create_desktop_shortcut.ps1"
    echo.
) else (
    echo.
    echo ========================================
    echo 编译失败！
    echo ========================================
    echo.
)

pause
