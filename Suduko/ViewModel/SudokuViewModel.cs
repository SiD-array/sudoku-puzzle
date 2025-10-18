/*
 * File: SudokuViewModel.cs
 * Description: This file contains the SudokuViewModel class which acts as the intermediary
 *              between the View and Model layers. It handles user input validation and
 *              coordinates Sudoku generation requests.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

using System;
using Sudoku.Model;

namespace Sudoku.ViewModel
{
    /// <summary>
    /// ViewModel class that handles the business logic for Sudoku generation.
    /// Acts as an intermediary between the View and Model layers, validating inputs
    /// and coordinating Sudoku board generation.
    /// </summary>
    public class SudokuViewModel
    {
        /// <summary>
        /// The Sudoku generator instance used to create boards and puzzles.
        /// </summary>
        private readonly SudokuGenerator _generator;

        /// <summary>
        /// Initializes a new instance of the SudokuViewModel class.
        /// </summary>
        public SudokuViewModel()
        {
            _generator = new SudokuGenerator();
        }

        /// <summary>
        /// Generates a Sudoku puzzle with the specified size and difficulty level.
        /// </summary>
        /// <param name="size">The size of the Sudoku board (4 or 9).</param>
        /// <param name="difficultyStr">The difficulty level as a string (easy, medium, or hard).</param>
        /// <returns>A tuple containing the solved board and puzzle board, or null if generation fails.</returns>
        public (SudokuBoard solved, SudokuBoard puzzle)? GenerateSudoku(int size, string difficultyStr)
        {
            // Validate board size
            if (size != 4 && size != 9)
            {
                Console.WriteLine("Invalid size. Use 4 or 9.");
                return null;
            }

            // Parse and validate difficulty level
            if (!Enum.TryParse(difficultyStr, true, out Difficulty difficulty))
            {
                Console.WriteLine("Invalid difficulty. Use easy, medium, or hard.");
                return null;
            }

            // Generate the Sudoku puzzle
            Console.WriteLine($"Generating {size}x{size} Sudoku ({difficulty})...");
            SudokuBoard solved = _generator.GenerateSolvedBoard(size);
            SudokuBoard puzzle = _generator.GeneratePuzzle(solved, difficulty);
            return (solved, puzzle);
        }
    }
}
