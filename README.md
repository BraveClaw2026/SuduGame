# 数独游戏 (SudokuGame)

一个基于 .NET Framework 4.7.2 的 Windows 桌面数独小游戏。

## 功能特性

- ✅ 自动生成不同难度的数独谜题
- ✅ 三种难度级别：简单、中等、困难
- ✅ 实时检查输入的正确性
- ✅ 游戏计时器
- ✅ 错误计数器
- ✅ 单元格高亮显示（行、列）
- ✅ 检查答案功能
- ✅ 显示完整答案
- ✅ 清空输入功能

## 如何编译

### 方法1：使用 Visual Studio
1. 打开 Visual Studio
2. 文件 -> 打开 -> 项目/解决方案
3. 选择 `SudokuGame.csproj`
4. 按 F6 或选择"生成"菜单

### 方法2：使用 MSBuild 命令
```bash
cd D:\WorkBuddy\SudokuGame
msbuild SudokuGame.csproj /p:Configuration=Release
```

## 游戏使用说明

### 开始新游戏
1. 选择难度（简单、中等、困难）
2. 点击"新游戏"按钮

### 游戏操作
- **输入数字**：点击单元格，输入1-9的数字
- **实时反馈**：
  - 输入正确：数字显示为绿色
  - 输入错误：数字显示为红色，错误计数增加
- **高亮显示**：点击的单元格所在行和列会高亮显示
- **检查答案**：点击"检查答案"按钮，检查当前输入
- **显示答案**：点击"显示答案"按钮查看完整答案
- **清空输入**：点击"清空输入"按钮清空所有用户输入

### 游戏完成
当所有格子正确填写后，游戏会显示完成提示，包括：
- 游戏用时
- 错误次数

## 创建桌面快捷方式

运行以下脚本创建桌面快捷方式：
```powershell
powershell -ExecutionPolicy Bypass -File "D:\WorkBuddy\SudokuGame\create_desktop_shortcut.ps1"
```

## 技术实现

### 数独生成算法
- 使用回溯法生成完整数独
- 随机挖孔创建谜题
- 根据难度级别控制挖孔数量

### 游戏逻辑
- 验证用户输入的正确性
- 实时更新游戏状态
- 提供完整的游戏控制功能

## 文件说明

- `SudokuGame.csproj` - 项目文件
- `Form1.cs` - 主窗体逻辑
- `SudokuGenerator.cs` - 数独生成算法
- `sudoku.ico` - 程序图标
- `create_desktop_shortcut.ps1` - 快捷方式创建脚本

## 系统要求
- Windows 7 或更高版本
- .NET Framework 4.7.2

## 注意事项
- 游戏过程中可以随时开始新游戏，但当前进度会丢失
- 显示答案后游戏会停止计时
- 游戏会保存当前谜题的状态，但程序重启后会重新生成
