# 创建数独游戏桌面快捷方式
$shell = New-Object -ComObject WScript.Shell
$desktop = [System.Environment]::GetFolderPath("Desktop")
$shortcut = $shell.CreateShortcut("$desktop\数独游戏.lnk")

# 设置快捷方式属性
$shortcut.TargetPath = "D:\WorkBuddy\SudokuGame\SudokuGame.exe"
$shortcut.WorkingDirectory = "D:\WorkBuddy\SudokuGame"
$shortcut.Description = "数独小游戏"
$shortcut.IconLocation = "D:\WorkBuddy\SudokuGame\sudoku.ico"
$shortcut.Save()

Write-Host "桌面快捷方式已创建！"
Write-Host "位置: $desktop\数独游戏.lnk"
