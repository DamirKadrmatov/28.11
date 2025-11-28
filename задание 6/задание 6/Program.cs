using System;
using System.Collections.Generic;

namespace SudokuSolver
{
    public class Sudoku
    {
        private int[,] board;

        public Sudoku(int[,] initialBoard)
        {
            board = (int[,])initialBoard.Clone();
        }

        // Основной метод решения
        public bool Solve()
        {
            return SolveSudoku(0, 0);
        }

        private bool SolveSudoku(int row, int col)
        {
            // Если дошли до конца, возвращаем true
            if (row == 9)
                return true;

            // Если текущая ячейка уже заполнена, переходим к следующей
            if (board[row, col] != 0)
            {
                if (col == 8)
                {
                    if (SolveSudoku(row + 1, 0))
                        return true;
                }
                else
                {
                    if (SolveSudoku(row, col + 1))
                        return true;
                }
                return false;
            }

            // Пробуем числа от 1 до 9
            for (int num = 1; num <= 9; num++)
            {
                if (IsValid(row, col, num))
                {
                    board[row, col] = num;

                    if (col == 8)
                    {
                        if (SolveSudoku(row + 1, 0))
                            return true;
                    }
                    else
                    {
                        if (SolveSudoku(row, col + 1))
                            return true;
                    }

                    board[row, col] = 0;
                }
            }

            return false;
        }

        
        private bool IsValid(int row, int col, int num)
        {
            // Проверка строки
            for (int i = 0; i < 9; i++)
            {
                if (board[row, i] == num)
                    return false;
            }

            
            for (int i = 0; i < 9; i++)
            {
                if (board[i, col] == num)
                    return false;
            }

            int startRow = row - row % 3;
            int startCol = col - col % 3;

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (board[startRow + i, startCol + j] == num)
                        return false;
                }
            }

            return true;
        }

      
        public void PrintBoard()
        {
            Console.WriteLine();

            for (int i = 0; i < 9; i++)
            {
                if (i > 0 && i % 3 == 0)
                    Console.WriteLine("├─────────┼─────────┼─────────┤");

                Console.Write("│ ");

                for (int j = 0; j < 9; j++)
                {
                    if (j > 0 && j % 3 == 0)
                        Console.Write("│ ");

                    Console.Write(board[i, j] == 0 ? ". " : $"{board[i, j]} ");
                }

                Console.WriteLine("│");
            }

            Console.WriteLine();
        }

        
        public bool IsSolvedCorrectly()
        {
            for (int i = 0; i < 9; i++)
            {
                if (!IsRowValid(i) || !IsColumnValid(i))
                    return false;
            }

            for (int i = 0; i < 9; i += 3)
            {
                for (int j = 0; j < 9; j += 3)
                {
                    if (!IsSquareValid(i, j))
                        return false;
                }
            }

            return true;
        }

        private bool IsRowValid(int row)
        {
            var numbers = new HashSet<int>();
            for (int col = 0; col < 9; col++)
            {
                if (board[row, col] == 0 || numbers.Contains(board[row, col]))
                    return false;
                numbers.Add(board[row, col]);
            }
            return true;
        }

        private bool IsColumnValid(int col)
        {
            var numbers = new HashSet<int>();
            for (int row = 0; row < 9; row++)
            {
                if (board[row, col] == 0 || numbers.Contains(board[row, col]))
                    return false;
                numbers.Add(board[row, col]);
            }
            return true;
        }

        private bool IsSquareValid(int startRow, int startCol)
        {
            var numbers = new HashSet<int>();
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    int num = board[startRow + i, startCol + j];
                    if (num == 0 || numbers.Contains(num))
                        return false;
                    numbers.Add(num);
                }
            }
            return true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== РЕШАТЕЛЬ СУДОКУ ===");

            int[,] difficultBoard = {
                {5, 3, 0, 0, 7, 0, 0, 0, 0},
                {6, 0, 0, 1, 9, 5, 0, 0, 0},
                {0, 9, 8, 0, 0, 0, 0, 6, 0},
                {8, 0, 0, 0, 6, 0, 0, 0, 3},
                {4, 0, 0, 8, 0, 3, 0, 0, 1},
                {7, 0, 0, 0, 2, 0, 0, 0, 6},
                {0, 6, 0, 0, 0, 0, 2, 8, 0},
                {0, 0, 0, 4, 1, 9, 0, 0, 5},
                {0, 0, 0, 0, 8, 0, 0, 7, 9}
            };

            Sudoku sudoku = new Sudoku(difficultBoard);

            Console.WriteLine("Исходная доска:");
            sudoku.PrintBoard();

            Console.WriteLine("\nРешение...");
            bool solved = sudoku.Solve();

            if (solved)
            {
                Console.WriteLine("Решенная доска:");
                sudoku.PrintBoard();

                Console.WriteLine($"Проверка решения: {(sudoku.IsSolvedCorrectly() ? "ПРАВИЛЬНО" : "НЕПРАВИЛЬНО")}");
            }
            else
            {
                Console.WriteLine("Решение не найдено!");
            }

            Console.WriteLine("\n=== ТЕСТ НА ПУСТОЙ ДОСКЕ ===");
            int[,] emptyBoard = new int[9, 9];
            Sudoku emptySudoku = new Sudoku(emptyBoard);

            if (emptySudoku.Solve())
            {
                Console.WriteLine("Пустая доска решена:");
                emptySudoku.PrintBoard();
            }
        }
    }
}
