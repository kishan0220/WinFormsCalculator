namespace WinFormsCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtDisplay = new System.Windows.Forms.TextBox();
            // Row 0 - special functions
            btnSqrt = MakeButton("√", 0, 0, btnSqrt_Click);
            btnSquare = MakeButton("x²", 0, 1, btnSquare_Click);
            btnReciprocal = MakeButton("1/x", 0, 2, btnReciprocal_Click);
            btnClear = MakeButton("C", 0, 3, btnClear_Click, accent: true);
            // Row 1
            btnNegate = MakeButton("+/-", 1, 0, btnNegate_Click);
            btnMod = MakeButton("%", 1, 1, btnOperator_Click); btnMod.Tag = "%";
            btnBackspace = MakeButton("⌫", 1, 2, btnBackspace_Click);
            btnDivide = MakeButton("÷", 1, 3, btnOperator_Click); btnDivide.Tag = "/";
            // Row 2
            btn7 = MakeButton("7", 2, 0, btnDigit_Click);
            btn8 = MakeButton("8", 2, 1, btnDigit_Click);
            btn9 = MakeButton("9", 2, 2, btnDigit_Click);
            btnMultiply = MakeButton("×", 2, 3, btnOperator_Click); btnMultiply.Tag = "*";
            // Row 3
            btn4 = MakeButton("4", 3, 0, btnDigit_Click);
            btn5 = MakeButton("5", 3, 1, btnDigit_Click);
            btn6 = MakeButton("6", 3, 2, btnDigit_Click);
            btnSubtract = MakeButton("−", 3, 3, btnOperator_Click); btnSubtract.Tag = "-";
            // Row 4
            btn1 = MakeButton("1", 4, 0, btnDigit_Click);
            btn2 = MakeButton("2", 4, 1, btnDigit_Click);
            btn3 = MakeButton("3", 4, 2, btnDigit_Click);
            btnAdd = MakeButton("+", 4, 3, btnOperator_Click); btnAdd.Tag = "+";
            // Row 5
            btn0 = MakeButton("0", 5, 0, btnDigit_Click, wide: true);
            btnDecimal = MakeButton(".", 5, 2, btnDecimal_Click);
            btnEquals = MakeButton("=", 5, 3, btnEquals_Click, accent: true);

            // Display
            txtDisplay.Dock = System.Windows.Forms.DockStyle.Top;
            txtDisplay.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular);
            txtDisplay.ReadOnly = true;
            txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            txtDisplay.Text = "0";
            txtDisplay.Height = 70;
            txtDisplay.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            txtDisplay.ForeColor = System.Drawing.Color.White;
            txtDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            txtDisplay.Padding = new System.Windows.Forms.Padding(10, 15, 10, 0);

            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(280, 420);
            this.Text = "Calculator";
            this.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(txtDisplay);
            foreach (var btn in _buttons) this.Controls.Add(btn);
        }

        private System.Collections.Generic.List<System.Windows.Forms.Button> _buttons = new();

        private System.Windows.Forms.Button MakeButton(string text, int row, int col,
            System.EventHandler handler, bool accent = false, bool wide = false)
        {
            int btnW = 60, btnH = 55, margin = 5;
            int startY = 80;
            var btn = new System.Windows.Forms.Button
            {
                Text = text,
                Size = new System.Drawing.Size(wide ? btnW * 2 + margin : btnW, btnH),
                Location = new System.Drawing.Point(margin + col * (btnW + margin), startY + row * (btnH + margin)),
                Font = new System.Drawing.Font("Segoe UI", 13F),
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                BackColor = accent
                    ? System.Drawing.Color.FromArgb(0, 120, 215)
                    : (row == 0 || col == 3)
                        ? System.Drawing.Color.FromArgb(60, 60, 60)
                        : System.Drawing.Color.FromArgb(50, 50, 50),
                ForeColor = System.Drawing.Color.White,
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += handler;
            _buttons.Add(btn);
            return btn;
        }

        // Controls
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9;
        private System.Windows.Forms.Button btnAdd, btnSubtract, btnMultiply, btnDivide, btnMod;
        private System.Windows.Forms.Button btnEquals, btnClear, btnBackspace, btnDecimal;
        private System.Windows.Forms.Button btnNegate, btnSqrt, btnSquare, btnReciprocal;
    }
}
