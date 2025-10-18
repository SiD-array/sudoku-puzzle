/*
 * File: ConsoleView.cs
 * Description: This file contains the ConsoleView class which handles the user interface
 *              for the Sudoku application. It processes command line arguments and displays
 *              the generated Sudoku puzzles in a formatted manner.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

using System;
using Sudoku.ViewModel;
using Sudoku.Model;

namespace Sudoku.View
{
    /// <summary>
    /// Handles the console-based user interface for the Sudoku application.
    /// Processes command line arguments and displays generated Sudoku puzzles.
    /// </summary>
    public class ConsoleView
    {
        /// <summary>
        /// The ViewModel instance used to handle business logic and Sudoku generation.
        /// </summary>
        private readonly SudokuViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the ConsoleView class.
        /// </summary>
        public ConsoleView()
        {
            _viewModel = new SudokuViewModel();
        }

        /// <summary>
        /// Runs the console application with the provided command line arguments.
        /// </summary>
        /// <param name="args">Command line arguments containing size and difficulty.</param>
        public void Run(string[] args)
        {
            // Validate command line arguments
            if (args.Length != 2)
            {
                Console.WriteLine("Usage: dotnet run <size> <difficulty>");
                Console.WriteLine("Example: dotnet run 9 hard");
                return;
            }

            // Parse and validate size argument
            if (!int.TryParse(args[0], out int size))
            {
                Console.WriteLine("Invalid size format. Use 4 or 9.");
                return;
            }

            string difficulty = args[1];

            // Generate Sudoku puzzle
            var result = _viewModel.GenerateSudoku(size, difficulty);
            if (result == null) return;

            var (solved, puzzle) = result.Value;

            // Display the results
            Console.WriteLine("\n Sudoku Solution:");
            solved.PrintBoard();

            Console.WriteLine($"\n Puzzle ({difficulty}):");
            puzzle.PrintBoard();
        }
    }
}
