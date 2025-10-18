/*
 * File: Difficulty.cs
 * Description: This file contains the Difficulty enum and helper class for Sudoku puzzle generation.
 *              It defines the available difficulty levels and their corresponding blank cell percentages.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

namespace Sudoku.Model
{
    /// <summary>
    /// Represents the difficulty levels available for Sudoku puzzle generation.
    /// </summary>
    public enum Difficulty
    {
        /// <summary>
        /// Easy difficulty level with fewer blank cells.
        /// </summary>
        Easy,
        /// <summary>
        /// Medium difficulty level with moderate number of blank cells.
        /// </summary>
        Medium,
        /// <summary>
        /// Hard difficulty level with many blank cells.
        /// </summary>
        Hard
    }

    /// <summary>
    /// Provides helper methods for working with Sudoku difficulty levels.
    /// </summary>
    public static class DifficultyHelper
    {
        /// <summary>
        /// Gets the percentage of cells that should be blank for the specified difficulty level.
        /// </summary>
        /// <param name="difficulty">The difficulty level to get the blank percentage for.</param>
        /// <returns>A double value between 0.0 and 1.0 representing the percentage of blank cells.</returns>
        public static double GetBlankPercentage(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => 0.40,   // 40% blanks
                Difficulty.Medium => 0.55, // 55% blanks
                Difficulty.Hard => 0.75,   // 75% blanks
                _ => 0.40
            };
        }
    }
}
