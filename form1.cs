using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NCalc;

namespace CalculatorForm
{
    public enum ButtonType
    {
        cmd,
        symbl
    }

    public class CalcButton
    {
        public ButtonType buttonType;
        public string calcInput;
        public Color color;
        public Button calcButton;

        public CalcButton(ButtonType nbt, string inp, Color nCol)
        {
            calcInput = inp;
            buttonType = nbt;
            color = nCol;
        }
    }

    public partial class Form1 : Form
    {
        List<string> calcInput = new List<string>();

        public CalcButton[] FirstRow = { new CalcButton(ButtonType.cmd, "MODE", Color.Blue), new CalcButton(ButtonType.cmd, "ANS", Color.Blue), new CalcButton(ButtonType.cmd, "DEL", Color.Red), new CalcButton(ButtonType.cmd, "=", Color.Green) };
        public CalcButton[] SecondRow = { new CalcButton(ButtonType.symbl, "1", Color.LightGray), new CalcButton(ButtonType.symbl, "2", Color.LightGray), new CalcButton(ButtonType.symbl, "3", Color.LightGray), new CalcButton(ButtonType.symbl, "(", Color.Yellow) };
        public CalcButton[] ThirdRow = { new CalcButton(ButtonType.symbl, "4", Color.LightGray), new CalcButton(ButtonType.symbl, "5", Color.LightGray), new CalcButton(ButtonType.symbl, "6", Color.LightGray), new CalcButton(ButtonType.symbl, ")", Color.Yellow) };
        public CalcButton[] FourthRow = { new CalcButton(ButtonType.symbl, "7", Color.LightGray), new CalcButton(ButtonType.symbl, "8", Color.LightGray), new CalcButton(ButtonType.symbl, "9", Color.LightGray), new CalcButton(ButtonType.symbl, "log(", Color.Purple) };
        public CalcButton[] FifthRow = { new CalcButton(ButtonType.symbl, "0", Color.LightGray), new CalcButton(ButtonType.symbl, "sin(", Color.Purple), new CalcButton(ButtonType.symbl, "cos(", Color.Purple), new CalcButton(ButtonType.symbl, "tan(", Color.Purple) };
        public CalcButton[] SixthRow = { new CalcButton(ButtonType.symbl, "+", Color.DarkBlue), new CalcButton(ButtonType.symbl, "-", Color.DarkBlue), new CalcButton(ButtonType.symbl, "*", Color.DarkBlue), new CalcButton(ButtonType.symbl, "/", Color.DarkBlue), new CalcButton(ButtonType.symbl, "abs(", Color.Purple) };
        public CalcButton[] SeventhRow = { new CalcButton(ButtonType.symbl, "^2", Color.Purple), new CalcButton(ButtonType.symbl, "^3", Color.Purple), new CalcButton(ButtonType.symbl, "sqrt(", Color.Purple), new CalcButton(ButtonType.symbl, ".", Color.LightGray) };

        Size calcHolderSize;
        Panel calcHolder;
        Label answerLine;
        Label answerBox;
        Panel answerFrame;
        Panel ButtonsFrame;
        float ansValue = 0;
        
        public Form1()
        {
            InitializeComponent();
        }

        void LoadButtons(CalcButton[][] calcButtons)
        {
            // 2% gap between buttons and around the ButtonsFrame border
            float gapPercent = 0.02f;
            int rows = calcButtons.Length;

            int gapX = (int)(ButtonsFrame.Width * gapPercent);
            int gapY = (int)(ButtonsFrame.Height * gapPercent);

            // Calculate uniform height based on total rows and vertical gaps
            int totalGapY = gapY * (rows + 1);
            int btnHeight = (ButtonsFrame.Height - totalGapY) / rows;

            for (int y = 0; y < rows; y++)
            {
                // Dynamically read row length (handles rows with 4 OR 5 buttons, like SixthRow)
                int cols = calcButtons[y].Length;
                int totalGapX = gapX * (cols + 1);
                int btnWidth = (ButtonsFrame.Width - totalGapX) / cols;

                for (int x = 0; x < cols; x++)
                {
                    CalcButton currentBtn = calcButtons[y][x];

                    // Create the visible WinForms Button
                    Button uiButton = new Button();
                    uiButton.Text = currentBtn.calcInput;
                    uiButton.BackColor = currentBtn.color;
                    uiButton.FlatStyle = FlatStyle.Flat;
                    uiButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

                    // Auto-adjust text color for readability on dark backgrounds
                    uiButton.ForeColor = (currentBtn.color == Color.DarkBlue || currentBtn.color == Color.Blue || currentBtn.color == Color.Purple)
                        ? Color.White
                        : Color.Black;

                    // Position relative to ButtonsFrame with border & inter-button padding
                    int posX = gapX + x * (btnWidth + gapX);
                    int posY = gapY + y * (btnHeight + gapY);

                    uiButton.Size = new Size(btnWidth, btnHeight);
                    uiButton.Location = new Point(posX, posY);

                    // Store reference and add to ButtonsFrame
                    currentBtn.calcButton = uiButton;
                    uiButton.Tag = currentBtn;

                    // Subscribe to the Click event
                    uiButton.Click += CalcButton_Click;
                    
                    ButtonsFrame.Controls.Add(uiButton);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Resize the Form to fit the calculator cleanly
            this.ClientSize = new Size(500, 1000);

            calcHolder = new Panel();
            calcHolder.Size = new Size(500, 1000);
            calcHolder.Location = new Point(0, 0);
            calcHolderSize = calcHolder.Size;
            calcHolder.BackColor = Color.Gray;
            this.Controls.Add(calcHolder);

            answerFrame = new Panel();
            answerFrame.Size = new Size((int)(calcHolderSize.Width * 0.9f), (int)(calcHolderSize.Height * 0.3f));
            answerFrame.Location = new Point((int)(calcHolderSize.Width * 0.05f), (int)(calcHolderSize.Height * 0.05f));
            answerFrame.BackColor = Color.DarkGray;
            calcHolder.Controls.Add(answerFrame);

            ButtonsFrame = new Panel();
            // Adjusted height to 0.55f so 0.4f Y-offset + 0.55f height leaves a 0.05f bottom margin
            ButtonsFrame.Size = new Size((int)(calcHolderSize.Width * 0.9f), (int)(calcHolderSize.Height * 0.55f));
            ButtonsFrame.Location = new Point((int)(calcHolderSize.Width * 0.05f), (int)(calcHolderSize.Height * 0.4f));
            ButtonsFrame.BackColor = Color.DarkGray;
            calcHolder.Controls.Add(ButtonsFrame);

            // Locations inside answerFrame are relative to answerFrame (starting at 0,0)
            answerLine = new Label();
            answerLine.Size = new Size(answerFrame.Width, (int)(answerFrame.Height * 0.4f));
            answerLine.Location = new Point(0, (int)(answerFrame.Height * 0.1f));
            answerLine.Font = new Font("Segoe UI", 14F);
            answerFrame.Controls.Add(answerLine);

            answerBox = new Label();
            answerBox.Size = new Size(answerFrame.Width, (int)(answerFrame.Height * 0.4f));
            answerBox.Location = new Point(0, (int)(answerFrame.Height * 0.5f));
            answerBox.TextAlign = ContentAlignment.MiddleRight;
            answerBox.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            answerFrame.Controls.Add(answerBox);

            // Pass jagged array of rows
            CalcButton[][] allRows = new CalcButton[][]
            {
                FirstRow, SecondRow, ThirdRow, FourthRow, FifthRow, SixthRow, SeventhRow
            };

            LoadButtons(allRows);
        }

        private void CalcButton_Click(object sender, EventArgs e)
        {
            // Cast the sender back to a WinForms Button, then retrieve your CalcButton data
            if (sender is Button clickedUiButton && clickedUiButton.Tag is CalcButton calcBtn)
            {
                if (calcBtn.buttonType == ButtonType.symbl)
                {
                    // Add symbol/number to your input list and update the display
                    calcInput.Add(calcBtn.calcInput);
                    answerLine.Text = string.Join("", calcInput);
                }
                else if (calcBtn.buttonType == ButtonType.cmd)
                {
                    // Handle commands ("MODE", "ANS", "DEL", "=")
                    switch (calcBtn.calcInput)
                    {
                        case "DEL":
                            if (calcInput.Count > 0)
                            {
                                calcInput.RemoveAt(calcInput.Count - 1);
                                answerLine.Text = string.Join("", calcInput);
                            }
                            break;
        
                        case "=":
                            var expr = new Expression(answerLine.Text);
                            expr.Parameters["[ANS]"] = ansValue;
                            var result = expr.Evaluate();
                            answerBox.Text = result;
                            ansValue = result;
                            break;
        
                        case "ANS":
                            calcInput.Add("[ANS]");
                            answerLine.Text = string.Join("", calcInput);
                            break;
        
                        case "MODE":
                            // Toggle Degrees / Radians
                            break;
                    }
                }
            }
        }
    }
}
