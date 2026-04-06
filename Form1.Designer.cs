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

        private enum ButtonKind { Digit, Operator, Special, Equals, Clear }

        private void InitializeComponent()
        {
            pnlDisplay = new System.Windows.Forms.Panel();
            lblExpression = new System.Windows.Forms.Label();
            txtDisplay = new System.Windows.Forms.TextBox();

            // Row 0 - scientific
            btnSqrt       = MakeButton("√",   0, 0, btnSqrt_Click,       ButtonKind.Special);
            btnSquare     = MakeButton("x²",  0, 1, btnSquare_Click,     ButtonKind.Special);
            btnReciprocal = MakeButton("1/x", 0, 2, btnReciprocal_Click, ButtonKind.Special);
            btnClear      = MakeButton("C",   0, 3, btnClear_Click,      ButtonKind.Clear);
            // Row 1
            btnNegate    = MakeButton("+/-", 1, 0, btnNegate_Click,    ButtonKind.Special);
            btnMod       = MakeButton("%",   1, 1, btnOperator_Click,  ButtonKind.Special);  btnMod.Tag = "%";
            btnBackspace = MakeButton("⌫",  1, 2, btnBackspace_Click, ButtonKind.Special);
            btnDivide    = MakeButton("÷",   1, 3, btnOperator_Click,  ButtonKind.Operator); btnDivide.Tag = "/";
            // Row 2
            btn7       = MakeButton("7", 2, 0, btnDigit_Click,     ButtonKind.Digit);
            btn8       = MakeButton("8", 2, 1, btnDigit_Click,     ButtonKind.Digit);
            btn9       = MakeButton("9", 2, 2, btnDigit_Click,     ButtonKind.Digit);
            btnMultiply = MakeButton("×", 2, 3, btnOperator_Click, ButtonKind.Operator); btnMultiply.Tag = "*";
            // Row 3
            btn4        = MakeButton("4", 3, 0, btnDigit_Click,     ButtonKind.Digit);
            btn5        = MakeButton("5", 3, 1, btnDigit_Click,     ButtonKind.Digit);
            btn6        = MakeButton("6", 3, 2, btnDigit_Click,     ButtonKind.Digit);
            btnSubtract = MakeButton("−", 3, 3, btnOperator_Click,  ButtonKind.Operator); btnSubtract.Tag = "-";
            // Row 4
            btn1   = MakeButton("1", 4, 0, btnDigit_Click,     ButtonKind.Digit);
            btn2   = MakeButton("2", 4, 1, btnDigit_Click,     ButtonKind.Digit);
            btn3   = MakeButton("3", 4, 2, btnDigit_Click,     ButtonKind.Digit);
            btnAdd = MakeButton("+", 4, 3, btnOperator_Click,  ButtonKind.Operator); btnAdd.Tag = "+";
            // Row 5
            btn0       = MakeButton("0", 5, 0, btnDigit_Click,    ButtonKind.Digit, wide: true);
            btnDecimal = MakeButton(".", 5, 2, btnDecimal_Click,  ButtonKind.Digit);
            btnEquals  = MakeButton("=", 5, 3, btnEquals_Click,   ButtonKind.Equals);

            // Expression label (shows e.g. "12 +")
            lblExpression.Dock = System.Windows.Forms.DockStyle.Top;
            lblExpression.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblExpression.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);
            lblExpression.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            lblExpression.Height = 26;
            lblExpression.Padding = new System.Windows.Forms.Padding(0, 0, 12, 0);
            lblExpression.Text = "";
            lblExpression.BackColor = System.Drawing.Color.FromArgb(24, 24, 24);

            // Main display
            txtDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            txtDisplay.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Regular);
            txtDisplay.ReadOnly = true;
            txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            txtDisplay.Text = "0";
            txtDisplay.BackColor = System.Drawing.Color.FromArgb(24, 24, 24);
            txtDisplay.ForeColor = System.Drawing.Color.White;
            txtDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            txtDisplay.Padding = new System.Windows.Forms.Padding(0, 0, 12, 8);

            // Display panel
            pnlDisplay.Dock = System.Windows.Forms.DockStyle.Top;
            pnlDisplay.Height = 100;
            pnlDisplay.BackColor = System.Drawing.Color.FromArgb(24, 24, 24);
            pnlDisplay.Controls.Add(txtDisplay);
            pnlDisplay.Controls.Add(lblExpression);

            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(320, 520);
            this.Text = "Calculator";
            this.BackColor = System.Drawing.Color.FromArgb(28, 28, 28);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(pnlDisplay);
            foreach (var btn in _buttons) this.Controls.Add(btn);
        }

        private System.Collections.Generic.List<System.Windows.Forms.Button> _buttons = new();

        private System.Windows.Forms.Button MakeButton(string text, int row, int col,
            System.EventHandler handler, ButtonKind kind, bool wide = false)
        {
            const int btnW = 68, btnH = 62, margin = 6, startX = 8, startY = 112;

            System.Drawing.Color bg, hover, down;
            switch (kind)
            {
                case ButtonKind.Operator:
                    bg    = System.Drawing.Color.FromArgb(200, 100, 20);
                    hover = System.Drawing.Color.FromArgb(220, 120, 35);
                    down  = System.Drawing.Color.FromArgb(175, 80, 10);
                    break;
                case ButtonKind.Equals:
                    bg    = System.Drawing.Color.FromArgb(0, 120, 215);
                    hover = System.Drawing.Color.FromArgb(20, 140, 235);
                    down  = System.Drawing.Color.FromArgb(0, 100, 190);
                    break;
                case ButtonKind.Clear:
                    bg    = System.Drawing.Color.FromArgb(180, 50, 50);
                    hover = System.Drawing.Color.FromArgb(200, 65, 65);
                    down  = System.Drawing.Color.FromArgb(155, 35, 35);
                    break;
                case ButtonKind.Special:
                    bg    = System.Drawing.Color.FromArgb(40, 40, 40);
                    hover = System.Drawing.Color.FromArgb(58, 58, 58);
                    down  = System.Drawing.Color.FromArgb(28, 28, 28);
                    break;
                default: // Digit
                    bg    = System.Drawing.Color.FromArgb(50, 50, 50);
                    hover = System.Drawing.Color.FromArgb(68, 68, 68);
                    down  = System.Drawing.Color.FromArgb(38, 38, 38);
                    break;
            }

            var btn = new System.Windows.Forms.Button
            {
                Text = text,
                Size = new System.Drawing.Size(wide ? btnW * 2 + margin : btnW, btnH),
                Location = new System.Drawing.Point(startX + col * (btnW + margin), startY + row * (btnH + margin)),
                Font = new System.Drawing.Font("Segoe UI", 14F),
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                BackColor = bg,
                ForeColor = System.Drawing.Color.White,
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = down;
            btn.Click += handler;
            _buttons.Add(btn);
            return btn;
        }

        // Controls
        private System.Windows.Forms.Panel pnlDisplay;
        private System.Windows.Forms.Label lblExpression;
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9;
        private System.Windows.Forms.Button btnAdd, btnSubtract, btnMultiply, btnDivide, btnMod;
        private System.Windows.Forms.Button btnEquals, btnClear, btnBackspace, btnDecimal;
        private System.Windows.Forms.Button btnNegate, btnSqrt, btnSquare, btnReciprocal;
    }
}
