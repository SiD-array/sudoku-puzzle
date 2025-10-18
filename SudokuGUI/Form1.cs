/*
 * File: Form1.cs
 * Description: This file contains the main GUI form for the Sudoku application.
 *              It provides a Windows Forms interface for displaying and interacting
 *              with Sudoku puzzles, including puzzle generation, user input, and validation.
 * Author: Siddharth Bhople
 * Date: 18 Oct 2025
 */

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Sudoku.ViewModel;
using Sudoku.Model;

namespace SudokuGUI
{
    /// <summary>
    /// Main form for the Sudoku GUI application.
    /// Displays Sudoku puzzles and allows user interaction for puzzle solving.
    /// </summary>
    public partial class SudokuForm : Form
    {
        private SudokuViewModel _viewModel;
        private SudokuBoard? _currentPuzzle;
        private SudokuBoard? _currentSolution;
        private TextBox[,]? _puzzleCells;
        private TextBox[,]? _solutionCells;
        private ComboBox? _sizeComboBox;
        private ComboBox? _difficultyComboBox;
        private Button? _generateButton;
        private Button? _validateButton;
        private Button? _showSolutionButton;
        private Label? _statusLabel;

        /// <summary>
        /// Initializes a new instance of the SudokuForm class.
        /// </summary>
        public SudokuForm()
        {
            InitializeComponent();
            _viewModel = new SudokuViewModel();
            SetupForm();
        }

        /// <summary>
        /// Sets up the form controls and layout.
        /// </summary>
        private void SetupForm()
        {
            this.Text = "Sudoku Puzzle Solver";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            CreateControls();
            LayoutControls();
        }

        /// <summary>
        /// Creates all the form controls.
        /// </summary>
        private void CreateControls()
        {
            // Size selection with label
            var sizeLabel = new Label
            {
                Text = "Size:",
                Location = new Point(30, 30),
                Size = new Size(40, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            _sizeComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(80, 28),
                Size = new Size(80, 25)
            };
            _sizeComboBox.Items.AddRange(new object[] { "4x4", "9x9" });
            _sizeComboBox.SelectedIndex = 1; // Default to 9x9

            // Difficulty selection with label
            var difficultyLabel = new Label
            {
                Text = "Difficulty:",
                Location = new Point(200, 30),
                Size = new Size(70, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            _difficultyComboBox = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(280, 28),
                Size = new Size(80, 25)
            };
            _difficultyComboBox.Items.AddRange(new object[] { "Easy", "Medium", "Hard" });
            _difficultyComboBox.SelectedIndex = 1; // Default to Medium

            // Generate button
            _generateButton = new Button
            {
                Text = "Generate Puzzle",
                Location = new Point(400, 25),
                Size = new Size(130, 35),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            _generateButton.Click += GenerateButton_Click;

            // Validate button
            _validateButton = new Button
            {
                Text = "Validate",
                Location = new Point(560, 25),
                Size = new Size(90, 35),
                BackColor = Color.LightGreen,
                Enabled = false,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            _validateButton.Click += ValidateButton_Click;

            // Show solution button
            _showSolutionButton = new Button
            {
                Text = "Show Solution",
                Location = new Point(680, 25),
                Size = new Size(130, 35),
                BackColor = Color.LightYellow,
                Enabled = false,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            _showSolutionButton.Click += ShowSolutionButton_Click;

            // Status label
            _statusLabel = new Label
            {
                Text = "Select size and difficulty, then click Generate Puzzle",
                Location = new Point(30, 80),
                Size = new Size(900, 30),
                ForeColor = Color.Blue,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            this.Controls.AddRange(new Control[] {
                sizeLabel, _sizeComboBox, difficultyLabel, _difficultyComboBox, 
                _generateButton, _validateButton, _showSolutionButton, _statusLabel
            });
        }

        /// <summary>
        /// Handles the Generate Puzzle button click event.
        /// </summary>
        private void GenerateButton_Click(object sender, EventArgs e)
        {
            try
            {
                int size = _sizeComboBox.SelectedIndex == 0 ? 4 : 9;
                string difficulty = _difficultyComboBox.SelectedItem.ToString().ToLower();

                _statusLabel.Text = "Generating puzzle...";
                _statusLabel.ForeColor = Color.Orange;
                Application.DoEvents();

                var result = _viewModel.GenerateSudoku(size, difficulty);
                if (result != null)
                {
                    var (solved, puzzle) = result.Value;
                    _currentSolution = solved;
                    _currentPuzzle = puzzle;

                    CreateSudokuGrids();
                    _validateButton.Enabled = true;
                    _showSolutionButton.Enabled = true;
                    _statusLabel.Text = $"Puzzle generated! {difficulty.ToUpper()} difficulty";
                    _statusLabel.ForeColor = Color.Green;
                }
                else
                {
                    _statusLabel.Text = "Failed to generate puzzle. Please try again.";
                    _statusLabel.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                _statusLabel.Text = $"Error: {ex.Message}";
                _statusLabel.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Handles the Validate button click event.
        /// </summary>
        private void ValidateButton_Click(object sender, EventArgs e)
        {
            if (_currentPuzzle == null || _puzzleCells == null) return;

            try
            {
                // Get user input from the puzzle grid
                for (int r = 0; r < _currentPuzzle.Size; r++)
                {
                    for (int c = 0; c < _currentPuzzle.Size; c++)
                    {
                        if (int.TryParse(_puzzleCells[r, c].Text, out int value) && value > 0)
                        {
                            _currentPuzzle.Grid[r, c] = value;
                        }
                        else
                        {
                            _currentPuzzle.Grid[r, c] = 0;
                        }
                    }
                }

                // Check if puzzle is complete first
                bool isComplete = true;
                for (int r = 0; r < _currentPuzzle.Size; r++)
                {
                    for (int c = 0; c < _currentPuzzle.Size; c++)
                    {
                        if (_currentPuzzle.Grid[r, c] == 0)
                        {
                            isComplete = false;
                            break;
                        }
                    }
                    if (!isComplete) break;
                }

                if (!isComplete)
                {
                    _statusLabel.Text = "Please fill in all empty cells before validating.";
                    _statusLabel.ForeColor = Color.Orange;
                    return;
                }

                // Validate using the same algorithm as generation
                bool isValid = ValidateSudoku(_currentPuzzle);
                
                if (isValid)
                {
                    _statusLabel.Text = "Congratulations! Your solution is correct!";
                    _statusLabel.ForeColor = Color.Green;
                }
                else
                {
                    _statusLabel.Text = "Solution is incorrect. Please check your answers.";
                    _statusLabel.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                _statusLabel.Text = $"Validation error: {ex.Message}";
                _statusLabel.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Handles the Show Solution button click event.
        /// </summary>
        private void ShowSolutionButton_Click(object sender, EventArgs e)
        {
            if (_currentSolution == null || _solutionCells == null) return;

            // Populate solution grid
            for (int r = 0; r < _currentSolution.Size; r++)
            {
                for (int c = 0; c < _currentSolution.Size; c++)
                {
                    _solutionCells[r, c].Text = _currentSolution.Grid[r, c].ToString();
                    _solutionCells[r, c].BackColor = Color.LightYellow;
                }
            }

            _statusLabel.Text = "Solution displayed in the right panel";
            _statusLabel.ForeColor = Color.Blue;
        }

        /// <summary>
        /// Creates the Sudoku grid controls for both puzzle and solution.
        /// </summary>
        private void CreateSudokuGrids()
        {
            // Clear existing grids
            ClearExistingGrids();

            int size = _currentPuzzle.Size;
            int cellSize = size == 9 ? 35 : 45; // Slightly larger cells
            int startY = 130; // More space from status label
            int puzzleStartX = 50; // More space from left edge
            int solutionStartX = 750; // Much more space between grids (700px gap)

            _puzzleCells = new TextBox[size, size];
            _solutionCells = new TextBox[size, size];

            // Create puzzle grid
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    // Puzzle cell
                    _puzzleCells[r, c] = new TextBox
                    {
                        Location = new Point(puzzleStartX + c * cellSize, startY + 20 + r * cellSize),
                        Size = new Size(cellSize, cellSize),
                        TextAlign = HorizontalAlignment.Center,
                        Font = new Font("Arial", size == 9 ? 12 : 14, FontStyle.Bold),
                        MaxLength = 1
                    };

                    // Only allow numbers 1-size
                    _puzzleCells[r, c].KeyPress += (s, e) =>
                    {
                        if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                            e.Handled = true;
                        else if (char.IsDigit(e.KeyChar))
                        {
                            int value = int.Parse(e.KeyChar.ToString());
                            if (value < 1 || value > size)
                                e.Handled = true;
                        }
                    };

                    // Set initial values (non-zero cells are read-only)
                    if (_currentPuzzle.Grid[r, c] != 0)
                    {
                        _puzzleCells[r, c].Text = _currentPuzzle.Grid[r, c].ToString();
                        _puzzleCells[r, c].ReadOnly = true;
                        _puzzleCells[r, c].BackColor = Color.LightGray;
                    }

                    // Solution cell
                    _solutionCells[r, c] = new TextBox
                    {
                        Location = new Point(solutionStartX + c * cellSize, startY + 20 + r * cellSize),
                        Size = new Size(cellSize, cellSize),
                        TextAlign = HorizontalAlignment.Center,
                        Font = new Font("Arial", size == 9 ? 12 : 14, FontStyle.Bold),
                        ReadOnly = true,
                        BackColor = Color.White
                    };

                    this.Controls.Add(_puzzleCells[r, c]);
                    this.Controls.Add(_solutionCells[r, c]);
                }
            }

            // Add labels with better positioning
            var puzzleLabel = new Label
            {
                Text = "PUZZLE (Fill in the blanks)",
                Location = new Point(puzzleStartX, startY - 5),
                Size = new Size(300, 30),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };

            var solutionLabel = new Label
            {
                Text = "SOLUTION",
                Location = new Point(solutionStartX, startY - 5),
                Size = new Size(200, 30),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };

            this.Controls.Add(puzzleLabel);
            this.Controls.Add(solutionLabel);

            // Add visual separators for sub-boxes
            AddGridSeparators(puzzleStartX, solutionStartX, startY + 20, size, cellSize);
        }

        /// <summary>
        /// Adds visual separators (black lines) to delineate 2x2 and 3x3 sub-boxes.
        /// </summary>
        /// <param name="puzzleStartX">X position of the puzzle grid.</param>
        /// <param name="solutionStartX">X position of the solution grid.</param>
        /// <param name="startY">Y position where grids start.</param>
        /// <param name="size">Size of the Sudoku grid (4 or 9).</param>
        /// <param name="cellSize">Size of each cell in pixels.</param>
        private void AddGridSeparators(int puzzleStartX, int solutionStartX, int startY, int size, int cellSize)
        {
            int boxSize = (int)Math.Sqrt(size); // 2 for 4x4, 3 for 9x9
            int gridSize = size * cellSize;

            // Create separator panels for puzzle grid
            for (int i = 1; i < boxSize; i++)
            {
                // Vertical separators
                var verticalSeparator = new Panel
                {
                    Location = new Point(puzzleStartX + i * boxSize * cellSize - 1, startY - 5),
                    Size = new Size(2, gridSize),
                    BackColor = Color.Black
                };

                // Horizontal separators
                var horizontalSeparator = new Panel
                {
                    Location = new Point(puzzleStartX, startY + (i * boxSize * cellSize - 1) - 5),
                    Size = new Size(gridSize, 2),
                    BackColor = Color.Black
                };

                this.Controls.Add(verticalSeparator);
                this.Controls.Add(horizontalSeparator);
            }

            // Create separator panels for solution grid
            for (int i = 1; i < boxSize; i++)
            {
                // Vertical separators
                var verticalSeparator = new Panel
                {
                    Location = new Point(solutionStartX + i * boxSize * cellSize - 1, startY - 5),
                    Size = new Size(2, gridSize),
                    BackColor = Color.Black
                };

                // Horizontal separators
                var horizontalSeparator = new Panel
                {
                    Location = new Point(solutionStartX, startY + (i * boxSize * cellSize - 1) - 5),
                    Size = new Size(gridSize, 2),
                    BackColor = Color.Black
                };

                this.Controls.Add(verticalSeparator);
                this.Controls.Add(horizontalSeparator);
            }
        }

        /// <summary>
        /// Clears existing grid controls from the form.
        /// </summary>
        private void ClearExistingGrids()
        {
            if (_puzzleCells != null)
            {
                for (int r = 0; r < _puzzleCells.GetLength(0); r++)
                {
                    for (int c = 0; c < _puzzleCells.GetLength(1); c++)
                    {
                        this.Controls.Remove(_puzzleCells[r, c]);
                        this.Controls.Remove(_solutionCells[r, c]);
                        _puzzleCells[r, c]?.Dispose();
                        _solutionCells[r, c]?.Dispose();
                    }
                }
            }

            // Remove any existing labels and separator panels
            var controlsToRemove = new List<Control>();
            foreach (Control control in this.Controls)
            {
                if (control is Label label && (label.Text.Contains("PUZZLE") || label.Text.Contains("SOLUTION")))
                {
                    controlsToRemove.Add(control);
                }
                else if (control is Panel panel && panel.BackColor == Color.Black && (panel.Size.Width <= 2 || panel.Size.Height <= 2))
                {
                    // Remove separator panels (black panels with width or height <= 2)
                    controlsToRemove.Add(control);
                }
            }

            foreach (var control in controlsToRemove)
            {
                this.Controls.Remove(control);
                control.Dispose();
            }
        }

        /// <summary>
        /// Validates a Sudoku board using the same algorithm as the generator.
        /// Checks both completeness and correctness of the solution.
        /// </summary>
        /// <param name="board">The Sudoku board to validate.</param>
        /// <returns>True if the board is valid and complete, false otherwise.</returns>
        private bool ValidateSudoku(SudokuBoard board)
        {
            int size = board.Size;
            int boxSize = board.BoxSize;

            // First check if the board is completely filled
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (board.Grid[r, c] == 0)
                    {
                        return false; // Board is not complete
                    }
                }
            }

            // Check rows for duplicates
            for (int r = 0; r < size; r++)
            {
                var rowNumbers = new List<int>();
                for (int c = 0; c < size; c++)
                {
                    if (rowNumbers.Contains(board.Grid[r, c]))
                        return false;
                    rowNumbers.Add(board.Grid[r, c]);
                }
            }

            // Check columns for duplicates
            for (int c = 0; c < size; c++)
            {
                var colNumbers = new List<int>();
                for (int r = 0; r < size; r++)
                {
                    if (colNumbers.Contains(board.Grid[r, c]))
                        return false;
                    colNumbers.Add(board.Grid[r, c]);
                }
            }

            // Check boxes for duplicates
            for (int boxRow = 0; boxRow < boxSize; boxRow++)
            {
                for (int boxCol = 0; boxCol < boxSize; boxCol++)
                {
                    var boxNumbers = new List<int>();
                    for (int r = 0; r < boxSize; r++)
                    {
                        for (int c = 0; c < boxSize; c++)
                        {
                            int actualRow = boxRow * boxSize + r;
                            int actualCol = boxCol * boxSize + c;
                            if (boxNumbers.Contains(board.Grid[actualRow, actualCol]))
                                return false;
                            boxNumbers.Add(board.Grid[actualRow, actualCol]);
                        }
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// Lays out the form controls.
        /// </summary>
        private void LayoutControls()
        {
            // Layout is handled in CreateControls method
        }
    }
}
