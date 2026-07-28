using System;
using System.Windows.Forms;
using System.ComponentModel;

namespace Assignment_4._1._2
{
    public partial class Form1 : Form
    {
        private readonly ICalculator _calculator;

        public Form1()
        {
            InitializeComponent();
            // Use the Math implementation of ICalculator
            _calculator = new Math();
        }

        private bool TryGetOperands(out double a, out double b)
        {
            a = 0;
            b = 0;
            if (!double.TryParse(txtOperand1.Text, out a))
            {
                MessageBox.Show("Invalid first number", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (!double.TryParse(txtOperand2.Text, out b))
            {
                MessageBox.Show("Invalid second number", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void ShowResult(double value)
        {
            txtResult.Text = value.ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryGetOperands(out var a, out var b)) return;
            var r = _calculator.Add(a, b);
            ShowResult(r);
            listBoxHistory.Items.Insert(0, $"{a} + {b} = {r}");
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (!TryGetOperands(out var a, out var b)) return;
            var r = _calculator.Subtract(a, b);
            ShowResult(r);
            listBoxHistory.Items.Insert(0, $"{a} - {b} = {r}");
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (!TryGetOperands(out var a, out var b)) return;
            var r = _calculator.Multiply(a, b);
            ShowResult(r);
            listBoxHistory.Items.Insert(0, $"{a} * {b} = {r}");
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (!TryGetOperands(out var a, out var b)) return;
            try
            {
                var r = _calculator.Divide(a, b);
                ShowResult(r);
                listBoxHistory.Items.Insert(0, $"{a} / {b} = {r}");
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Cannot divide by zero", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtOperand1.Text = string.Empty;
            txtOperand2.Text = string.Empty;
            txtResult.Text = string.Empty;
            listBoxHistory.Items.Clear();
        }

        private void NumberField_Validating(object sender, CancelEventArgs e)
        {
            if (sender is not TextBox tb) return;

            // Empty is considered invalid here
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                errorProvider.SetError(tb, "Please enter a number");
                e.Cancel = true;
                return;
            }

            if (!double.TryParse(tb.Text, out _))
            {
                errorProvider.SetError(tb, "Invalid number");
                e.Cancel = true;
                tb.SelectAll();
                return;
            }

            // Clear previous error
            errorProvider.SetError(tb, string.Empty);
        }
    }
}
