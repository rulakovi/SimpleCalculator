using System.Security.Cryptography.X509Certificates;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //Help.txt
            string path = System.IO.Path.Combine(
            AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }


        //inputs = TextBox num1 & Textbox num2
        //result / messages sent through Label resultLabel
        //buttons AddButton & SubtractButton
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        //Add button
        private void AddButton_Click(object sender, EventArgs e)
        {
            // Validate and convert inputs
            if (double.TryParse(num1.Text, out double number1) &&
                double.TryParse(num2.Text, out double number2))
            {
                // Calculate addition
                double result = number1 + number2;

                // Display result
                resultLabel.Text = "Result: " + result;
            }
            else
            {
                MessageBox.Show(
                    "Please enter valid numbers in both fields.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                resultLabel.Text = "Result:";
            }
        }

        //Subtract button
        private void SubtractButton_Click(object sender, EventArgs e)
        {
            // Validate and convert inputs
            if (double.TryParse(num1.Text, out double number1) &&
                double.TryParse(num2.Text, out double number2))
            {
                // Calculate subtraction
                double result = number1 - number2;

                // Display result
                resultLabel.Text = "Result: " + result;
            }
            else
            {
                MessageBox.Show(
                    "Please enter valid numbers in both fields.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                resultLabel.Text = "Result:";
            }
        }

        //Multiply button
        private void MultiplyButton_Click(object sender, EventArgs e)
        {
            // Validate and convert inputs
            if (double.TryParse(num1.Text, out double number1) &&
                double.TryParse(num2.Text, out double number2))
            {
                // Calculate multiplication
                double result = number1 * number2;

                // Display result
                resultLabel.Text = "Result: " + result;
            }
            else
            {
                MessageBox.Show(
                    "Please enter valid numbers in both fields.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                resultLabel.Text = "Result:";
            }
        }

        //Divide button
        private void DivideButton_Click(object sender, EventArgs e)
        {
            // Validate and convert inputs
            if (double.TryParse(num1.Text, out double number1) &&
                double.TryParse(num2.Text, out double number2))
            {
                // Check for division by zero
                if (number2 == 0)
                {
                    MessageBox.Show(
                        "Cannot divide by zero.",
                        "Division Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    resultLabel.Text = "Result:";
                }
                else
                {
                    // Calculate division
                    double result = number1 / number2;

                    // Display result
                    resultLabel.Text = "Result: " + result;
                }
            }
            else
            {
                MessageBox.Show(
                    "Please enter valid numbers in both fields.",
                    "Invalid Input",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                resultLabel.Text = "Result:";
            }
        }
    }
}