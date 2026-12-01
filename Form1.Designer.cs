namespace SimpleCalculator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            num1 = new TextBox();
            SubtractButton = new Button();
            AddButton = new Button();
            num2 = new TextBox();
            resultLabel = new Label();
            result = new Label();
            title = new Label();
            MultiplyButton = new Button();
            DivideButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 33);
            label1.Name = "label1";
            label1.Size = new Size(182, 20);
            label1.TabIndex = 0;
            label1.Text = "Please enter two numbers:";
            // 
            // num1
            // 
            num1.Location = new Point(25, 113);
            num1.Name = "num1";
            num1.Size = new Size(125, 27);
            num1.TabIndex = 1;
            // 
            // SubtractButton
            // 
            SubtractButton.Location = new Point(187, 323);
            SubtractButton.Name = "SubtractButton";
            SubtractButton.Size = new Size(127, 77);
            SubtractButton.TabIndex = 2;
            SubtractButton.Text = "Subtract(-)";
            SubtractButton.UseVisualStyleBackColor = true;
            SubtractButton.Click += SubtractButton_Click;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(25, 323);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(129, 77);
            AddButton.TabIndex = 3;
            AddButton.Text = "Add(+)";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // num2
            // 
            num2.Location = new Point(25, 164);
            num2.Name = "num2";
            num2.Size = new Size(125, 27);
            num2.TabIndex = 4;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Location = new Point(25, 67);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(0, 20);
            resultLabel.TabIndex = 5;
            // 
            // result
            // 
            result.AutoSize = true;
            result.Location = new Point(586, 33);
            result.Name = "result";
            result.Size = new Size(0, 20);
            result.TabIndex = 6;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Location = new Point(337, 9);
            title.Name = "title";
            title.Size = new Size(126, 20);
            title.TabIndex = 7;
            title.Text = "Simple Calculator";
            // 
            // MultiplyButton
            // 
            MultiplyButton.Location = new Point(353, 323);
            MultiplyButton.Name = "MultiplyButton";
            MultiplyButton.Size = new Size(127, 77);
            MultiplyButton.TabIndex = 8;
            MultiplyButton.Text = "Multiply(x)";
            MultiplyButton.UseVisualStyleBackColor = true;
            MultiplyButton.Click += MultiplyButton_Click;
            // 
            // DivideButton
            // 
            DivideButton.Location = new Point(519, 323);
            DivideButton.Name = "DivideButton";
            DivideButton.Size = new Size(127, 77);
            DivideButton.TabIndex = 9;
            DivideButton.Text = "Divide(/)";
            DivideButton.UseVisualStyleBackColor = true;
            DivideButton.Click += DivideButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(DivideButton);
            Controls.Add(MultiplyButton);
            Controls.Add(title);
            Controls.Add(result);
            Controls.Add(resultLabel);
            Controls.Add(num2);
            Controls.Add(AddButton);
            Controls.Add(SubtractButton);
            Controls.Add(num1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox num1;
        private Button SubtractButton;
        private Button AddButton;
        private TextBox num2;
        private Label resultLabel;
        private Label result;
        private Label title;
        private Button MultiplyButton;
        private Button DivideButton;
    }
}
