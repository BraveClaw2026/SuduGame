using System;
using System.Collections.Generic;
using System.Linq;

namespace SudokuGame
{
    public class SudokuGenerator
    {
        private Random random = new Random();
        private int[,] board = new int[9, 9];

        // 生成完整的数独
        public int[,] GenerateCompleteSudoku()
        {
            // 初始化新盘
            board = new int[9, 9];
            
            // 填充对角线上的3个3x3宫格（它们是独立的）
            FillDiagonalBoxes();

            // 填充剩余格子
            if (!SolveSudoku(0, 0))
            {
                // 如果求解失败，递归重新生成
                return GenerateCompleteSudoku();
            }

            return board;
        }

        // 填充对角线上的宫格
        private void FillDiagonalBoxes()
        {
            for (int k = 0; k < 9; k += 3)
            {
                FillBox(k, k);
            }
        }

        // 填充一个3x3宫格
        private void FillBox(int rowStart, int colStart)
        {
            int num;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    do
                    {
                        num = random.Next(1, 10);
                    } while (!IsSafeInBox(rowStart, colStart, num));
                    board[rowStart + i, colStart + j] = num;
                }
            }
        }

        // 检查数字在宫格中是否安全
        private bool IsSafeInBox(int rowStart, int colStart, int num)
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[rowStart + i, colStart + j] == num)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // 检查数字是否可以放置
        private bool IsSafe(int row, int col, int num)
        {
            // 检查行
            for (int j = 0; j < 9; j++)
            {
                if (board[row, j] == num)
                {
                    return false;
                }
            }

            // 检查列
            for (int i = 0; i < 9; i++)
            {
                if (board[i, col] == num)
                {
                    return false;
                }
            }

            // 检查3x3宫格
            int boxRowStart = row - row % 3;
            int boxColStart = col - col % 3;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[boxRowStart + i, boxColStart + j] == num)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // 回溯法求解数独
        private bool SolveSudoku(int row, int col)
        {
            // 如果已经完成了所有行和列，返回true
            if (row == 9)
            {
                return true;
            }

            // 如果到达列尾，移动到下一行
            if (col == 9)
            {
                return SolveSudoku(row + 1, 0);
            }

            // 如果当前单元格已经有数字，跳过
            if (board[row, col] != 0)
            {
                return SolveSudoku(row, col + 1);
            }

            // 尝试1-9的数字
            for (int num = 1; num <= 9; num++)
            {
                if (IsSafe(row, col, num))
                {
                    board[row, col] = num;
                    if (SolveSudoku(row, col + 1))
                    {
                        return true;
                    }
                    board[row, col] = 0; // 回溯
                }
            }

            return false;
        }

        // 生成谜题（挖孔） - 使用类来返回结果
        public PuzzleResult GeneratePuzzle(int difficulty)
        {
            int[,] solution = GenerateCompleteSudoku();
            int[,] puzzle = (int[,])solution.Clone();

            int cellsToRemove;
            switch (difficulty)
            {
                case 1: // 简单
                    cellsToRemove = 30;
                    break;
                case 2: // 中等
                    cellsToRemove = 40;
                    break;
                case 3: // 困难
                    cellsToRemove = 50;
                    break;
                default:
                    cellsToRemove = 40;
                    break;
            }

            // 随机移除数字
            var positions = new System.Collections.Generic.List<System.Tuple<int, int>>();
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    positions.Add(System.Tuple.Create(i, j));
                }
            }

            // 打乱顺序
            positions = positions.OrderBy(x => random.Next()).ToList();

            for (int i = 0; i < cellsToRemove && i < positions.Count; i++)
            {
                puzzle[positions[i].Item1, positions[i].Item2] = 0;
            }

            return new PuzzleResult { Puzzle = puzzle, Solution = solution };
        }

        public class PuzzleResult
        {
            public int[,] Puzzle { get; set; }
            public int[,] Solution { get; set; }
        }
    }
}
