/*
 * File: SudokuBoard.cs
 * Description: This file contains the SudokuBoard class which represents a Sudoku game board.
 *              It provides functionality to create, manipulate, and display Sudoku grids
 *              of different sizes (4x4 and 9x9) with proper formatting.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

using System;

namespace Sudoku.Model
{
    /// <summary>
    /// Represents a Sudoku game board with support for different grid sizes.
    /// Provides methods to create, clear, and display Sudoku grids with proper formatting.
    /// </summary>
    public class SudokuBoard
    {
        /// <summary>
        /// Gets the size of the Sudoku board (4 for 4x4, 9 for 9x9).
        /// </summary>
        public int Size { get; private set; }
        
        /// <summary>
        /// Gets the size of each sub-box within the Sudoku board (2 for 4x4, 3 for 9x9).
        /// </summary>
        public int BoxSize { get; private set; }
        
        /// <summary>
        /// Gets the 2D array representing the Sudoku grid where 0 represents an empty cell.
        /// </summary>
        public int[,] Grid { get; private set; }

        /// <summary>
        /// Initializes a new instance of the SudokuBoard class with the specified size.
        /// </summary>
        /// <param name="size">The size of the Sudoku board. Must be 4 or 9.</param>
        /// <exception cref="ArgumentException">Thrown when size is not 4 or 9.</exception>
        public SudokuBoard(int size)
        {
            if (size != 4 && size != 9)
                throw new ArgumentException("Size must be 4 or 9");

            Size = size;
            BoxSize = (int)Math.Sqrt(size);
            Grid = new int[size, size];
        }

        /// <summary>
        /// Clears the entire Sudoku board by setting all cells to 0 (empty).
        /// </summary>
        public void Clear()
        {
            // Iterate through all cells and set them to 0 (empty)
            for (int r = 0; r < Size; r++)
                for (int c = 0; c < Size; c++)
                    Grid[r, c] = 0;
        }

        /// <summary>
        /// Prints the Sudoku board to the console with proper formatting.
        /// Displays the board with visual separators between sub-boxes and uses 'X' for empty cells.
        /// </summary>
        public void PrintBoard()
        {
            if (Size == 9)
            {
                // Format for 9x9 Sudoku matching the image specification
                string horizontalSeparator = "|-------+-------+-------|";
                
                // Print each row of the 9x9 grid
                for (int r = 0; r < Size; r++)
                {
                    // Add horizontal separator before every 3rd row (top and between 3x3 blocks)
                    if (r % 3 == 0)
                        Console.WriteLine(horizontalSeparator);

                    // Start each row with a vertical bar
                    Console.Write("|");
                    
                    // Print each cell in the row
                    for (int c = 0; c < Size; c++)
                    {
                        // Add vertical separator between 3x3 blocks (every 3rd column)
                        if (c % 3 == 0 && c > 0)
                            Console.Write(" |");
                        
                        // Print cell value: 'X' for empty (0), number for filled cells
                        Console.Write($" {(Grid[r, c] == 0 ? "X" : Grid[r, c].ToString())}");
                    }
                    // End row with vertical bar and newline
                    Console.WriteLine(" |");
                }
                // Add final horizontal separator at bottom
                Console.WriteLine(horizontalSeparator);
            }
            else
            {
                // Format for 4x4 Sudoku (simpler format with 2x2 blocks)
                string horizontalSeparator = "|-----+-----|";
                
                // Print each row of the 4x4 grid
                for (int r = 0; r < Size; r++)
                {
                    // Add horizontal separator before every 2nd row (top and between 2x2 blocks)
                    if (r % 2 == 0)
                        Console.WriteLine(horizontalSeparator);

                    // Start each row with a vertical bar
                    Console.Write("|");
                    
                    // Print each cell in the row
                    for (int c = 0; c < Size; c++)
                    {
                        // Add vertical separator between 2x2 blocks (every 2nd column)
                        if (c % 2 == 0 && c > 0)
                            Console.Write(" |");
                        
                        // Print cell value: 'X' for empty (0), number for filled cells
                        Console.Write($" {(Grid[r, c] == 0 ? "X" : Grid[r, c].ToString())}");
                    }
                    // End row with vertical bar and newline
                    Console.WriteLine(" |");
                }
                // Add final horizontal separator at bottom
                Console.WriteLine(horizontalSeparator);
            }
        }
    }
}





