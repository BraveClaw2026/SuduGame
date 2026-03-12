using System;
using System.Drawing;
using System.Windows.Forms;
using Sunny.UI;

namespace SudokuGame
{
    public partial class Form1 : UIForm
    {
        public UITextBox[,] cells ;
        public SudokuGenerator generator = new SudokuGenerator();
        public int[,] solution;
        public int[,] puzzle;
        public int selectedRow = -1;
        public int selectedCol = -1;
        public int difficulty = 2; // 默认中等难度

        // UI 控件
        public UIPanel sudokuPanel;
        public UIButton btnNewGame;
        public UIButton btnCheck;
        public UIButton btnSolve;
        public UIButton btnClear;
        public UIComboBox cmbDifficulty;
        public UILabel lblTimer=new UILabel();
        public UILabel lblMistakes=new UILabel();
        public Timer gameTimer=new Timer();
        public int timeElapsed = 0;
        public int mistakes = 0;

        // 记录用户已填写的正确单元格
        public bool[,] correctCells = new bool[9, 9];

        public Form1()
        {
            InitializeComponent();
            InitializeControls();
            InitializeGame();
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.SuspendLayout();
            //
            // Form1
            //
            this.ClientSize = new System.Drawing.Size(850, 620);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UIForm";
            this.Text = "🎮 数独挑战";
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 800, 480);
            this.ResumeLayout(false);
        }

        // 初始化所有UI控件
        private void InitializeControls()
        {
            // 初始化单元格数组
            cells = new UITextBox[9, 9];

            // 初始化数独面板
            sudokuPanel = new UIPanel();
            sudokuPanel.Location = new Point(20, 20);
            sudokuPanel.Size = new Size(540, 540);
            sudokuPanel.BackColor = Color.FromArgb(248, 248, 252);
            sudokuPanel.Radius = 15;
            sudokuPanel.RectColor = Color.FromArgb(200, 200, 200);
            sudokuPanel.RectSize = 1;
            //sudokuPanel.Paint += SudokuPanel_Paint;
            this.Controls.Add(sudokuPanel);

            // 创建81个单元格
            CreateSudokuCells();

            // 创建标题标签
            UILabel lblTitle = new UILabel();
            lblTitle.Location = new Point(580, 20);
            lblTitle.Size = new Size(250, 40);
            lblTitle.Text = "🎯 数独挑战";
            lblTitle.Font = new Font("Microsoft YaHei UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(51, 51, 51);
            lblTitle.TextAlign= ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitle);

            // 难度标签
            UILabel lblDifficulty = new UILabel();
            lblDifficulty.Location = new Point(580, 75);
            lblDifficulty.Size = new Size(60, 30);
            lblDifficulty.Text = "难度：";
            lblDifficulty.Font = new Font("Microsoft YaHei UI", 12);
            lblDifficulty.ForeColor = Color.FromArgb(102, 102, 102);
            this.Controls.Add(lblDifficulty);

            // 初始化难度下拉框
            cmbDifficulty = new UIComboBox();
            cmbDifficulty.Location = new Point(640, 75);
            cmbDifficulty.Size = new Size(120, 32);
            cmbDifficulty.Items.Add("简单");
            cmbDifficulty.Items.Add("中等");
            cmbDifficulty.Items.Add("困难");
            cmbDifficulty.SelectedIndex = 1;
            cmbDifficulty.Font = new Font("Microsoft YaHei UI", 11);
            cmbDifficulty.RectColor = Color.FromArgb(189, 189, 189);
            cmbDifficulty.SelectedIndexChanged += CmbDifficulty_SelectedIndexChanged;
            this.Controls.Add(cmbDifficulty);

            // 计时器信息面板
            UIPanel timerPanel = new UIPanel();
            timerPanel.Location = new Point(580, 120);
            timerPanel.Size = new Size(250, 100);
            timerPanel.FillColor = Color.FromArgb(70, 130, 180);
            timerPanel.Radius = 12;
            timerPanel.RectColor = Color.FromArgb(52, 108, 153);
            timerPanel.RectSize = 2;
            this.Controls.Add(timerPanel);

            // 计时器标签
            UILabel lblTimerLabel = new UILabel();
            lblTimerLabel.Location = new Point(20, 15);
            lblTimerLabel.Size = new Size(210, 30);
            lblTimerLabel.Text = "⏱️ 游戏时间";
            lblTimerLabel.Font = new Font("Microsoft YaHei UI", 11);
            lblTimerLabel.ForeColor = Color.Black;
            timerPanel.Controls.Add(lblTimerLabel);

            lblTimer.Location = new Point(20, 45);
            lblTimer.Size = new Size(210, 45);
            lblTimer.Font = new Font("Consolas", 24, FontStyle.Bold);
            lblTimer.ForeColor = Color.Black;
            lblTimer.TextAlign = ContentAlignment.MiddleCenter;
            timerPanel.Controls.Add(lblTimer);

            // 错误次数信息面板
            UIPanel mistakesPanel = new UIPanel();
            mistakesPanel.Location = new Point(580, 230);
            mistakesPanel.Size = new Size(250, 100);
            mistakesPanel.FillColor = Color.FromArgb(220, 53, 69);
            mistakesPanel.Radius = 12;
            mistakesPanel.RectColor = Color.FromArgb(173, 43, 55);
            mistakesPanel.RectSize = 2;
            this.Controls.Add(mistakesPanel);

            // 错误次数标签
            UILabel lblMistakesLabel = new UILabel();
            lblMistakesLabel.Location = new Point(20, 15);
            lblMistakesLabel.Size = new Size(210, 30);
            lblMistakesLabel.Text = "❌ 错误次数";
            lblMistakesLabel.Font = new Font("Microsoft YaHei UI", 11);
            lblMistakesLabel.ForeColor = Color.Red;
            mistakesPanel.Controls.Add(lblMistakesLabel);

            lblMistakes.Location = new Point(20, 45);
            lblMistakes.Size = new Size(210, 45);
            lblMistakes.Font = new Font("Consolas", 24, FontStyle.Bold);
            lblMistakes.ForeColor = Color.Red;
            lblMistakes.TextAlign = ContentAlignment.MiddleCenter;
            mistakesPanel.Controls.Add(lblMistakes);

            // 新游戏按钮
            btnNewGame = new UIButton();
            btnNewGame.Location = new Point(580, 350);
            btnNewGame.Size = new Size(250, 45);
            btnNewGame.Text = "🎲 新游戏";
            btnNewGame.Font = new Font("Microsoft YaHei UI", 13, FontStyle.Bold);
            //btnNewGame.Symbol = 61543;
            //btnNewGame.SymbolSize = 20;
            btnNewGame.Radius = 8;
            btnNewGame.FillColor = Color.FromArgb(40, 167, 69);
            btnNewGame.RectColor = Color.FromArgb(30, 126, 52);
            btnNewGame.RectSize = 2;
            btnNewGame.ForeColor = Color.White;
            //btnNewGame.SymbolColor = Color.White;
            btnNewGame.Cursor = Cursors.Hand;
            btnNewGame.Click += BtnNewGame_Click;
            this.Controls.Add(btnNewGame);

            // 检查按钮
            btnCheck = new UIButton();
            btnCheck.Location = new Point(580, 405);
            btnCheck.Size = new Size(120, 45);
            btnCheck.Text = "✓ 检查";
            btnCheck.Font = new Font("Microsoft YaHei UI", 13, FontStyle.Bold);
            btnCheck.Radius = 8;
            btnCheck.FillColor = Color.FromArgb(13, 110, 253);
            btnCheck.RectColor = Color.FromArgb(10, 88, 202);
            btnCheck.RectSize = 2;
            btnCheck.ForeColor = Color.White;
            btnCheck.Cursor = Cursors.Hand;
            btnCheck.Click += BtnCheck_Click;
            this.Controls.Add(btnCheck);

            // 解答按钮
            btnSolve = new UIButton();
            btnSolve.Location = new Point(710, 405);
            btnSolve.Size = new Size(120, 45);
            btnSolve.Text = "💡 解答";
            btnSolve.Font = new Font("Microsoft YaHei UI", 13, FontStyle.Bold);
            btnSolve.Radius = 8;
            btnSolve.FillColor = Color.FromArgb(255, 193, 7);
            btnSolve.RectColor = Color.FromArgb(204, 154, 6);
            btnSolve.RectSize = 2;
            btnSolve.ForeColor = Color.FromArgb(51, 51, 51);
            btnSolve.Cursor = Cursors.Hand;
            btnSolve.Click += BtnSolve_Click;
            this.Controls.Add(btnSolve);

            // 清空按钮
            btnClear = new UIButton();
            btnClear.Location = new Point(580, 460);
            btnClear.Size = new Size(250, 45);
            btnClear.Text = "🗑️ 清空输入";
            btnClear.Font = new Font("Microsoft YaHei UI", 13, FontStyle.Bold);
            btnClear.Radius = 8;
            btnClear.FillColor = Color.FromArgb(108, 117, 125);
            btnClear.RectColor = Color.FromArgb(86, 93, 100);
            btnClear.RectSize = 2;
            btnClear.ForeColor = Color.White;
            btnClear.Cursor = Cursors.Hand;
            btnClear.Click += BtnClear_Click;
            this.Controls.Add(btnClear);

            // 初始化游戏计时器
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
        }

        // 难度选择改变事件
        private void CmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            difficulty = cmbDifficulty.SelectedIndex + 1;

            // 显示确认对话框
            string difficultyText = cmbDifficulty.SelectedItem.ToString();
            DialogResult result = MessageBox.Show(
                $"🎮 切换到{difficultyText}难度？当前进度将丢失，确定要继续吗？",
                "难度切换",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 开始新游戏
                NewGame();
            }
            else
            {
                // 恢复原来的选择
                cmbDifficulty.SelectedIndex = difficulty - 1;
            }
        }

        public void CreateSudokuCells()
        {
            int cellSize = 54; // 正方形单元格大小
            int cellSpacing = 2; // 单元格之间的间距
            int boxSpacing = 5; // 宫格之间的间距

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    cells[row, col] = new UITextBox();

                    // 计算位置，宫格之间有更大的间距
                    int boxRow = row / 3;
                    int boxCol = col / 3;
                    int x = col * (cellSize + cellSpacing) + boxCol * boxSpacing + 5;
                    int y = row * (cellSize + cellSpacing) + boxRow * boxSpacing + 5;

                    cells[row, col].Location = new Point(x, y);
                    cells[row, col].Size = new Size(cellSize, cellSize);
                    cells[row, col].TextAlignment = ContentAlignment.MiddleCenter;
                    cells[row, col].Font = new Font("Segoe UI", 18, FontStyle.Bold);
                    cells[row, col].MaxLength = 1;
                    cells[row, col].Tag = (row, col);
                    cells[row, col].KeyPress += Cell_KeyPress;
                    cells[row, col].Click += Cell_Click;
                    cells[row, col].Enter += Cell_Enter;

                    // 设置SunnyUI样式
                    cells[row, col].Style = UIStyle.Custom;
                    cells[row, col].RectColor = Color.FromArgb(200, 200, 200);
                    cells[row, col].RectSize = 1;
                    cells[row, col].Radius = 6;

                    // 为每个宫（3x3区域）设置不同的背景色
                    Color boxColor = GetBoxColor(boxRow, boxCol);
                    cells[row, col].FillColor = boxColor;

                    sudokuPanel.Controls.Add(cells[row, col]);
                }
            }
        }

        // 获取宫格颜色 - 根据宫的序号设置蓝色或浅蓝色
        private Color GetBoxColor(int boxRow, int boxCol)
        {
            // 计算宫的序号（1-9）
            int boxNumber = boxRow * 3 + boxCol + 1;

            // 宫格序号：2、4、6、8 为蓝色，1、3、5、7 为浅蓝色
            if (boxNumber == 2 || boxNumber == 4 || boxNumber == 6 || boxNumber == 8)
            {
                // 蓝色宫格
                return Color.FromArgb(135, 206, 250); // 天蓝色
            }
            else if (boxNumber == 1 || boxNumber == 3 || boxNumber == 5 || boxNumber == 7)
            {
                // 浅蓝色宫格
                return Color.FromArgb(173, 216, 230); // 浅蓝色
            }
            else
            {
                // 中心宫格（9号）使用白色
                return Color.White;
            }
        }

        // 获取宫格名称
        private string GetBoxName(int boxRow, int boxCol)
        {
            string[,] boxNames = new string[3, 3]
            {
                { "A", "B", "C" },
                { "D", "E", "F" },
                { "G", "H", "I" }
            };
            return boxNames[boxRow, boxCol];
        }

        //// 绘制宫格边界线
        //private void SudokuPanel_Paint(object sender, PaintEventArgs e)
        //{
        //    Graphics g = e.Graphics;
        //    int cellSize = 52;
        //    int cellSpacing = 2;
        //    int boxSpacing = 4;
            
        //    // 使用更突出的颜色绘制宫格边界线
        //    using (Pen borderPen = new Pen(Color.FromArgb(50, 50, 50), 4)) // 深灰色，4像素粗，更显眼
        //    {
        //        // 绘制垂直宫格边界线（2条）
        //        for (int i = 1; i <= 2; i++)
        //        {
        //            // 计算边界线位置，与单元格位置对齐
        //            int x = i * (3 * (cellSize + cellSpacing) + boxSpacing);
        //            g.DrawLine(borderPen, x, 0, x, sudokuPanel.Height);
        //        }
                
        //        // 绘制水平宫格边界线（2条）
        //        for (int i = 1; i <= 2; i++)
        //        {
        //            // 计算边界线位置，与单元格位置对齐
        //            int y = i * (3 * (cellSize + cellSpacing) + boxSpacing);
        //            g.DrawLine(borderPen, 0, y, sudokuPanel.Width, y);
        //        }
        //    }
            
        //    // 使用稍细的线条绘制每个单元格的边框（可选，如果看起来太密集可以注释掉）
        //    using (Pen cellPen = new Pen(Color.FromArgb(200, 200, 200), 1)) // 浅灰色，1像素粗
        //    {
        //        // 绘制所有单元格的垂直边框
        //        for (int col = 0; col <= 9; col++)
        //        {
        //            int boxCol = col / 3;
        //            int x = col * (cellSize + cellSpacing) + boxCol * boxSpacing;
        //            g.DrawLine(cellPen, x, 0, x, sudokuPanel.Height);
        //        }
                
        //        // 绘制所有单元格的水平边框
        //        for (int row = 0; row <= 9; row++)
        //        {
        //            int boxRow = row / 3;
        //            int y = row * (cellSize + cellSpacing) + boxRow * boxSpacing;
        //            g.DrawLine(cellPen, 0, y, sudokuPanel.Width, y);
        //        }
        //    }
        //}

        private void InitializeGame()
        {
            NewGame();
            gameTimer.Start();
        }

        private void NewGame()
        {
            var result = generator.GeneratePuzzle(difficulty);
            puzzle = result.Puzzle;
            solution = result.Solution;
            LoadPuzzle();
            timeElapsed = 0;
            mistakes = 0;
            UpdateUI();
            gameTimer.Start();
            
            // 刷新数独面板以显示边界线
            if (sudokuPanel != null)
            {
                sudokuPanel.Invalidate();
            }
        }

        private void LoadPuzzle()
        {
            if (puzzle == null || cells == null) return;

            // 重置正确单元格标记
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    correctCells[row, col] = false;
                }
            }

            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (puzzle[row, col] != 0)
                    {
                        cells[row, col].Text = puzzle[row, col].ToString();
                        cells[row, col].ReadOnly = true;
                        // 题目单元格使用对应的宫格颜色
                        int boxRow = row / 3;
                        int boxCol = col / 3;
                        cells[row, col].FillColor = GetBoxColor(boxRow, boxCol);
                        cells[row, col].ForeColor = Color.FromArgb(51, 51, 51);
                    }
                    else
                    {
                        cells[row, col].Text = "";
                        cells[row, col].ReadOnly = false;
                        // 用户填写的单元格背景色统一为白色
                        cells[row, col].FillColor = Color.White;
                        cells[row, col].ForeColor = Color.FromArgb(30, 144, 255);
                    }
                }
            }
        }

        private void UpdateUI()
        {
            lblTimer.Text = $"{timeElapsed / 60:00}:{timeElapsed % 60:00}";
            lblMistakes.Text = $"{mistakes}";
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeElapsed++;
            UpdateUI();
        }

        private void Cell_KeyPress(object sender, KeyPressEventArgs e)
        {
            UITextBox cell = sender as UITextBox;
            if (cell == null || cell.ReadOnly) return;

            // 只允许输入1-9和退格键
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(e.KeyChar) && (e.KeyChar < '1' || e.KeyChar > '9'))
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(e.KeyChar) && solution != null)
            {
                var (row, col) = ((int, int))cell.Tag;
                int input = int.Parse(e.KeyChar.ToString());

                if (input != solution[row, col])
                {
                    cell.ForeColor = Color.Red;
                    mistakes++;
                    UpdateUI();
                }
                else
                {
                    cell.ForeColor = Color.FromArgb(34, 139, 34);
                    // 标记该单元格为正确
                    correctCells[row, col] = true;
                    // 设置背景色为浅绿色
                    cell.FillColor = Color.FromArgb(165, 255, 165);

                    // 检查是否所有单元格都已填写完毕
                    CheckIfCompleted();
                }
            }
            else if (char.IsControl(e.KeyChar) && e.KeyChar == (char)Keys.Back)
            {
                // 用户按下退格键，清除正确标记
                var (row, col) = ((int, int))cell.Tag;
                correctCells[row, col] = false;
                cell.ForeColor = Color.FromArgb(30, 144, 255);
            }
        }

        // 检查是否所有单元格都已填写完毕
        private void CheckIfCompleted()
        {
            if (solution == null) return;

            bool allFilled = true;
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (!cells[row, col].ReadOnly)
                    {
                        if (string.IsNullOrEmpty(cells[row, col].Text))
                        {
                            allFilled = false;
                            break;
                        }
                    }
                }
                if (!allFilled) break;
            }

            // 如果所有单元格都已填写，自动检查结果
            if (allFilled)
            {
                AutoCheckResult();
            }
        }

        // 自动检查结果
        private void AutoCheckResult()
        {
            if (solution == null) return;

            bool allCorrect = true;
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (!cells[row, col].ReadOnly)
                    {
                        int input;
                        if (int.TryParse(cells[row, col].Text, out input))
                        {
                            if (input == solution[row, col])
                            {
                                cells[row, col].FillColor = Color.FromArgb(165, 255, 165);
                            }
                            else
                            {
                                cells[row, col].FillColor = Color.FromArgb(255, 205, 205);
                                allCorrect = false;
                            }
                        }
                        else
                        {
                            cells[row, col].FillColor = Color.FromArgb(255, 205, 205);
                            allCorrect = false;
                        }
                    }
                }
            }

            if (allCorrect)
            {
                gameTimer.Stop();
                MessageBox.Show($"🎉 恭喜！你完成了数独！

" +
                               $"⏱️ 用时: {timeElapsed / 60:00}:{timeElapsed % 60:00}
" +
                               $"❌ 错误次数: {mistakes}", "游戏完成",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("⚠️ 还有错误。
红色格子表示错误。", "检查结果",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Cell_Click(object sender, EventArgs e)
        {
            UITextBox cell = sender as UITextBox;
            if (cell == null) return;

            var (row, col) = ((int, int))cell.Tag;
            selectedRow = row;
            selectedCol = col;

            // 高亮选中行和列
            ClearHighlights();
            HighlightRowAndColumn(row, col);
        }

        private void Cell_Enter(object sender, EventArgs e)
        {
            Cell_Click(sender, e);
        }

        private void ClearHighlights()
        {
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (!cells[row, col].ReadOnly)
                    {
                        // 用户填写的正确单元格保持浅绿色
                        if (correctCells[row, col])
                        {
                            cells[row, col].FillColor = Color.FromArgb(165, 255, 165);
                        }
                        else
                        {
                            // 用户填写的其他单元格恢复为白色
                            cells[row, col].FillColor = Color.White;
                        }
                    }
                    else
                    {
                        // 只读单元格（题目数字）使用浅灰色
                        cells[row, col].FillColor = Color.FromArgb(240, 240, 240);
                    }
                }
            }
        }

        private void HighlightRowAndColumn(int row, int col)
        {
            // 获取当前单元格所在的3x3宫格的起始位置
            int boxRowStart = (row / 3) * 3;
            int boxColStart = (col / 3) * 3;

            // 高亮行（黄色）
            for (int c = 0; c < 9; c++)
            {
                if (!cells[row, c].ReadOnly)
                {
                    // 跳过已填写的正确单元格（保持浅绿色）
                    if (!correctCells[row, c])
                    {
                        cells[row, c].FillColor = Color.FromArgb(255, 255, 153); // 黄色
                    }
                }
            }

            // 高亮列（橙色）
            for (int r = 0; r < 9; r++)
            {
                if (!cells[r, col].ReadOnly)
                {
                    // 跳过已填写的正确单元格（保持浅绿色）
                    if (!correctCells[r, col])
                    {
                        cells[r, col].FillColor = Color.FromArgb(255, 200, 100); // 橙色
                    }
                }
            }

            // 高亮宫（粉红色）
            for (int r = boxRowStart; r < boxRowStart + 3; r++)
            {
                for (int c = boxColStart; c < boxColStart + 3; c++)
                {
                    if (!cells[r, c].ReadOnly)
                    {
                        // 跳过已填写的正确单元格（保持浅绿色）
                        if (!correctCells[r, c])
                        {
                            cells[r, c].FillColor = Color.FromArgb(255, 182, 193); // 粉红色
                        }
                    }
                }
            }

            // 高亮当前单元格（紫色，优先级最高）
            if (!cells[row, col].ReadOnly)
            {
                cells[row, col].FillColor = Color.FromArgb(186, 85, 211); // 紫色
            }
        }

        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("🎲 开始新游戏？当前进度将丢失，确定要继续吗？", "新游戏",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                NewGame();
            }
        }

        private void BtnCheck_Click(object sender, EventArgs e)
        {
            if (solution == null)
            {
                MessageBox.Show("⏱️ 请先开始新游戏。", "提示",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            bool allCorrect = true;
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    if (!cells[row, col].ReadOnly)
                    {
                        if (string.IsNullOrEmpty(cells[row, col].Text))
                        {
                            cells[row, col].FillColor = Color.FromArgb(255, 200, 200);
                            allCorrect = false;
                        }
                        else
                        {
                            int input;
                            if (int.TryParse(cells[row, col].Text, out input))
                            {
                                if (input == solution[row, col])
                                {
                                    cells[row, col].FillColor = Color.FromArgb(200, 255, 200);
                                }
                                else
                                {
                                    cells[row, col].FillColor = Color.FromArgb(255, 200, 200);
                                    allCorrect = false;
                                }
                            }
                            else
                            {
                                cells[row, col].FillColor = Color.FromArgb(255, 200, 200);
                                allCorrect = false;
                            }
                        }
                    }
                }
            }

            if (allCorrect)
            {
                gameTimer.Stop();
                MessageBox.Show("恭喜！你完成了数独！\n" +
                               $"用时: {timeElapsed / 60:D2}:{timeElapsed % 60:D2}\n" +
                               $"错误次数: {mistakes}", "游戏完成", 
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("⚠️ 还有错误或未填的格子。红色格子表示错误或未填写。", "检查结果",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSolve_Click(object sender, EventArgs e)
        {
            if (solution == null)
            {
                MessageBox.Show("⏱️ 请先开始新游戏。", "提示",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            
            if (MessageBox.Show("💡 显示答案？当前输入将丢失，确定要继续吗？", "显示答案",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int row = 0; row < 9; row++)
                {
                    for (int col = 0; col < 9; col++)
                    {
                        cells[row, col].Text = solution[row, col].ToString();
                        cells[row, col].ReadOnly = true;
                        cells[row, col].ForeColor = Color.DarkGreen;
                    }
                }
                gameTimer.Stop();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要清空所有输入吗？", "清空输入",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int row = 0; row < 9; row++)
                {
                    for (int col = 0; col < 9; col++)
                    {
                        if (!cells[row, col].ReadOnly)
                        {
                            cells[row, col].Text = "";
                            cells[row, col].ForeColor = Color.FromArgb(30, 144, 255);
                            cells[row, col].FillColor = Color.White;
                            correctCells[row, col] = false;
                        }
                    }
                }
                mistakes = 0;
                UpdateUI();
            }
        }
    }
}
