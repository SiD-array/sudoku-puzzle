/*
 * File: Program.cs
 * Description: This file contains the main entry point for the Sudoku application.
 *              It initializes the console view and starts the application with
 *              the provided command line arguments.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

using Sudoku.View;

/// <summary>
/// Main program class that serves as the entry point for the Sudoku application.
/// </summary>
class Program
{
    /// <summary>
    /// Main entry point for the application.
    /// </summary>
    /// <param name="args">Command line arguments containing size and difficulty.</param>
    public static void Main(string[] args)
    {
        ConsoleView view = new ConsoleView();
        view.Run(args);
    }
}
