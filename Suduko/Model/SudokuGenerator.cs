/*
 * File: SudokuGenerator.cs
 * Description: This file contains the SudokuGenerator class which handles the generation
 *              of solved Sudoku boards and puzzle creation with different difficulty levels.
 *              Uses backtracking algorithm to generate valid Sudoku solutions.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

using System;
using System.Collections.Generic;

namespace Sudoku.Model
{
    /// <summary>
    /// Generates Sudoku boards and puzzles using backtracking algorithm.
    /// Provides methods to create solved boards and generate puzzles with specified difficulty levels.
    /// </summary>
    public class SudokuGenerator
    {
        /// <summary>
        /// Random number generator used for shuffling numbers and selecting cells to remove.
        /// </summary>
        private Random random = new Random();

        /// <summary>
        /// Generates a completely solved Sudoku board of the specified size.
        /// </summary>
        /// <param name="size">The size of the Sudoku board (4 or 9).</param>
        /// <returns>A SudokuBoard object containing a valid solved Sudoku puzzle.</returns>
        public SudokuBoard GenerateSolvedBoard(int size)
        {
            SudokuBoard board = new SudokuBoard(size);
            FillBoard(board, 0, 0);
            return board;
        }

        /// <summary>
        /// Recursively fills the Sudoku board using backtracking algorithm.
        /// </summary>
        /// <param name="board">The Sudoku board to fill.</param>
        /// <param name="row">The current row being processed.</param>
        /// <param name="col">The current column being processed.</param>
        /// <returns>True if the board was successfully filled, false otherwise.</returns>
        private bool FillBoard(SudokuBoard board, int row, int col)
        {
            int size = board.Size;
            // Calculate next position: move to next row if at end of column, otherwise next column
            int nextRow = (col == size - 1) ? row + 1 : row;
            int nextCol = (col + 1) % size;

            // Base case: if we've processed all rows, the board is complete
            if (row == size) return true;

            // Create list of possible numbers (1 to size) and shuffle for randomness
            List<int> numbers = new List<int>();
            for (int i = 1; i <= size; i++) numbers.Add(i);
            Shuffle(numbers);

            // Try each number in the shuffled list
            foreach (int num in numbers)
            {
                if (IsValid(board, row, col, num))
                {
                    // Place the number and recursively try to fill the rest
                    board.Grid[row, col] = num;
                    if (FillBoard(board, nextRow, nextCol))
                        return true;
                    // Backtrack: remove the number if it doesn't lead to a solution
                    board.Grid[row, col] = 0;
                }
            }

            // No valid number found for this position
            return false;
        }

        /// <summary>
        /// Shuffles a list of integers using Fisher-Yates shuffle algorithm.
        /// </summary>
        /// <param name="list">The list of integers to shuffle.</param>
        private void Shuffle(List<int> list)
        {
            // Fisher-Yates shuffle algorithm
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        /// <summary>
        /// Checks if placing a number at the specified position is valid according to Sudoku rules.
        /// </summary>
        /// <param name="board">The Sudoku board to check.</param>
        /// <param name="row">The row position to check.</param>
        /// <param name="col">The column position to check.</param>
        /// <param name="num">The number to check for validity.</param>
        /// <returns>True if the number can be placed at the position, false otherwise.</returns>
        private bool IsValid(SudokuBoard board, int row, int col, int num)
        {
            int size = board.Size;
            int boxSize = board.BoxSize;

            // Check if number already exists in the same row or column
            for (int i = 0; i < size; i++)
            {
                if (board.Grid[row, i] == num || board.Grid[i, col] == num)
                    return false;
            }

            // Check if number already exists in the same 3x3 (or 2x2) box
            int startRow = row - row % boxSize;  // Calculate box start row
            int startCol = col - col % boxSize;  // Calculate box start column

            for (int r = 0; r < boxSize; r++)
                for (int c = 0; c < boxSize; c++)
                    if (board.Grid[startRow + r, startCol + c] == num)
                        return false;

            return true;
        }

        /// <summary>
        /// Generates a Sudoku puzzle by removing cells from a solved board based on difficulty level.
        /// </summary>
        /// <param name="solvedBoard">The solved Sudoku board to create a puzzle from.</param>
        /// <param name="difficulty">The difficulty level determining how many cells to remove.</param>
        /// <returns>A SudokuBoard object containing the puzzle with appropriate number of blank cells.</returns>
        public SudokuBoard GeneratePuzzle(SudokuBoard solvedBoard, Difficulty difficulty)
        {
            // Create a copy of the solved board to work with
            SudokuBoard puzzle = new SudokuBoard(solvedBoard.Size);
            Array.Copy(solvedBoard.Grid, puzzle.Grid, solvedBoard.Grid.Length);

            // Calculate how many cells to remove based on difficulty
            int totalCells = puzzle.Size * puzzle.Size;
            int blanks = (int)(totalCells * DifficultyHelper.GetBlankPercentage(difficulty));

            // Randomly select cells to remove, ensuring no duplicates
            List<int> removed = new List<int>();
            while (removed.Count < blanks)
            {
                int index = random.Next(totalCells);
                if (!removed.Contains(index))
                {
                    removed.Add(index);
                    // Convert 1D index to 2D coordinates
                    int r = index / puzzle.Size;
                    int c = index % puzzle.Size;
                    puzzle.Grid[r, c] = 0;  // Set cell to empty
                }
            }

            return puzzle;
        }
    }
}
