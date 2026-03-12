using System;

namespace SudokuGame
{
    class SudokuGeneratorTest
    {
        static void Main()
        {
            Console.WriteLine("测试数独生成器...");
            
            var generator = new SudokuGenerator();
            
            Console.WriteLine("生成完整数独...");
            var sudoku = generator.GenerateCompleteSudoku();
            
            Console.WriteLine("生成的数独：");
            PrintSudoku(sudoku);
            
            if (IsValidSudoku(sudoku))
            {
                Console.WriteLine("✓ 数独有效！");
            }
            else
            {
                Console.WriteLine("✗ 数独无效！");
            }
            
            Console.WriteLine("生成谜题（中等难度）...");
            var result = generator.GeneratePuzzle(2);
            
            Console.WriteLine("谜题：");
            PrintSudoku(result.Puzzle);
            
            Console.WriteLine("答案：");
            PrintSudoku(result.Solution);
            
            Console.WriteLine("按任意键退出...");
            Console.ReadKey();
        }
        
        static void PrintSudoku(int[,] sudoku)
        {
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 9; j++)
                {
                    Console.Write(sudoku[i, j] == 0 ? ". " : sudoku[i, j] + " ");
                    if (j % 3 == 2 && j < 8) Console.Write("| ");
                }
                Console.WriteLine();
                if (i % 3 == 2 && i < 8)
                {
                    Console.WriteLine("------+-------+------");
                }
            }
        }
        
        static bool IsValidSudoku(int[,] sudoku)
        {
            // 检查行
            for (int i = 0; i < 9; i++)
            {
                bool[] used = new bool[10];
                for (int j = 0; j < 9; j++)
                {
                    int num = sudoku[i, j];
                    if (num != 0 && used[num])
                    {
                        return false;
                    }
                    used[num] = true;
                }
            }
            
            // 检查列
            for (int j = 0; j < 9; j++)
            {
                bool[] used = new bool[10];
                for (int i = 0; i < 9; i++)
                {
                    int num = sudoku[i, j];
                    if (num != 0 && used[num])
                    {
                        return false;
                    }
                    used[num] = true;
                }
            }
            
            // 检查3x3宫格
            for (int boxRow = 0; boxRow < 3; boxRow++)
            {
                for (int boxCol = 0; boxCol < 3; boxCol++)
                {
                    bool[] used = new bool[10];
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            int num = sudoku[boxRow * 3 + i, boxCol * 3 + j];
                            if (num != 0 && used[num])
                            {
                                return false;
                            }
                            used[num] = true;
                        }
                    }
                }
            }
            
            return true;
        }
    }
}
