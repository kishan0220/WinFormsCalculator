using System;
using System.Windows.Forms;

namespace WinFormsCalculator
{
    public partial class Form1 : Form
    {
        private double _firstOperand = 0;
        private string _operator = "";
        private bool _isNewEntry = true;
        private bool _operatorPressed = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void AppendDigit(string digit)
        {
            if (_isNewEntry || _operatorPressed)
            {
                txtDisplay.Text = digit;
                _isNewEntry = false;
                _operatorPressed = false;
            }
            else
            {
                if (txtDisplay.Text == "0") txtDisplay.Text = digit;
                else txtDisplay.Text += digit;
            }
        }

        private void AppendDecimal()
        {
            if (_operatorPressed || _isNewEntry)
            {
                txtDisplay.Text = "0.";
                _isNewEntry = false;
                _operatorPressed = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        private void SetOperator(string op)
        {
            if (!_isNewEntry && _operator != "" && !_operatorPressed)
                Calculate();

            _firstOperand = double.Parse(txtDisplay.Text);
            _operator = op;
            _operatorPressed = true;
            lblExpression.Text = $"{txtDisplay.Text} {op}";
        }

        private void Calculate()
        {
            if (_operator == "" || _isNewEntry) return;

            double second = double.Parse(txtDisplay.Text);
            double result = _operator switch
            {
                "+" => _firstOperand + second,
                "-" => _firstOperand - second,
                "*" => _firstOperand * second,
                "/" => second == 0 ? throw new DivideByZeroException() : _firstOperand / second,
                "%" => _firstOperand % second,
                _ => second
            };

            txtDisplay.Text = FormatResult(result);
            lblExpression.Text = "";
            _operator = "";
            _isNewEntry = true;
        }

        private string FormatResult(double value)
        {
            return value == Math.Floor(value) && !double.IsInfinity(value)
                ? ((long)value).ToString()
                : value.ToString("G10");
        }

        // --- Button Click Handlers ---

        private void btnDigit_Click(object sender, EventArgs e) =>
            AppendDigit(((Button)sender).Text);

        private void btnDecimal_Click(object sender, EventArgs e) =>
            AppendDecimal();

        private void btnOperator_Click(object sender, EventArgs e) =>
            SetOperator(((Button)sender).Tag?.ToString() ?? "");

        private void btnEquals_Click(object sender, EventArgs e)
        {
            try { Calculate(); }
            catch (DivideByZeroException) { txtDisplay.Text = "Error"; lblExpression.Text = ""; _isNewEntry = true; _operator = ""; }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            lblExpression.Text = "";
            _firstOperand = 0;
            _operator = "";
            _isNewEntry = true;
            _operatorPressed = false;
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (_isNewEntry || txtDisplay.Text.Length <= 1)
            {
                txtDisplay.Text = "0";
                _isNewEntry = true;
            }
            else
            {
                txtDisplay.Text = txtDisplay.Text[..^1];
            }
        }

        private void btnNegate_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val) && val != 0)
                txtDisplay.Text = FormatResult(-val);
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                if (val < 0) { txtDisplay.Text = "Error"; _isNewEntry = true; return; }
                txtDisplay.Text = FormatResult(Math.Sqrt(val));
                _isNewEntry = true;
            }
        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                txtDisplay.Text = FormatResult(val * val);
                _isNewEntry = true;
            }
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                if (val == 0) { txtDisplay.Text = "Error"; _isNewEntry = true; return; }
                txtDisplay.Text = FormatResult(1 / val);
                _isNewEntry = true;
            }
        }
    }
}
