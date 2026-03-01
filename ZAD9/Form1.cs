using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZAD8
{
    public partial class Form1 : Form
    {
        private Label titleLabel;
        private Label firstNumberLabel;
        private Label secondNumberLabel;
        private Label resultLabel;
        private TextBox firstNumberTextBox;
        private TextBox secondNumberTextBox;
        private Button calculateButton;
        private Button clearButton;
        private ListBox historyListBox;
        private ComboBox operationComboBox;
        private CheckBox darkModeCheckBox;

        public Form1()
        {
            InitializeComponent();


            this.Text = "Приложение";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            titleLabel = new Label();
            titleLabel.Text = "ВЫЧИСЛИТЬ";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.Blue;
            titleLabel.Location = new Point(150, 20);
            titleLabel.Size = new Size(200, 30);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            firstNumberLabel = new Label();
            firstNumberLabel.Text = "Первое число:";
            firstNumberLabel.Location = new Point(50, 70);
            firstNumberLabel.Size = new Size(100, 25);

            firstNumberTextBox = new TextBox();
            firstNumberTextBox.Location = new Point(160, 70);
            firstNumberTextBox.Size = new Size(150, 25);

            secondNumberLabel = new Label();
            secondNumberLabel.Text = "Второе число:";
            secondNumberLabel.Location = new Point(50, 110);
            secondNumberLabel.Size = new Size(100, 25);

            secondNumberTextBox = new TextBox();
            secondNumberTextBox.Location = new Point(160, 110);
            secondNumberTextBox.Size = new Size(150, 25);

            operationComboBox = new ComboBox();
            operationComboBox.Location = new Point(320, 90);
            operationComboBox.Size = new Size(100, 25);
            operationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            operationComboBox.Items.Add("Сложение");
            operationComboBox.Items.Add("Вычитание");
            operationComboBox.Items.Add("Умножение");
            operationComboBox.Items.Add("Деление");
            operationComboBox.SelectedIndex = 0;

            calculateButton = new Button();
            calculateButton.Text = "=";
            calculateButton.Location = new Point(50, 160);
            calculateButton.Size = new Size(70, 40);
            calculateButton.BackColor = Color.LightGreen;
            calculateButton.Font = new Font("Arial", 14, FontStyle.Bold);
            calculateButton.Click += CalculateButton_Click;

            clearButton = new Button();
            clearButton.Text = "C";
            clearButton.Location = new Point(130, 160);
            clearButton.Size = new Size(70, 40);
            clearButton.BackColor = Color.LightCoral;
            clearButton.Font = new Font("Arial", 14, FontStyle.Bold);
            clearButton.Click += ClearButton_Click;

            resultLabel = new Label();
            resultLabel.Text = "Результат: ";
            resultLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            resultLabel.Location = new Point(50, 220);
            resultLabel.Size = new Size(380, 40);
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;

            historyListBox = new ListBox();
            historyListBox.Location = new Point(50, 280);
            historyListBox.Size = new Size(380, 80);

            darkModeCheckBox = new CheckBox();
            darkModeCheckBox.Text = "Темная тема";
            darkModeCheckBox.Location = new Point(50, 370);
            darkModeCheckBox.Size = new Size(120, 30);
            darkModeCheckBox.CheckedChanged += DarkModeCheckBox_CheckedChanged;

            Button testButton = new Button();
            testButton.Text = "Тест";
            testButton.Location = new Point(320, 160);
            testButton.Size = new Size(70, 40);
            testButton.Click += TestButton_Click;
            this.Controls.Add(testButton);

            this.Controls.Add(titleLabel);
            this.Controls.Add(firstNumberLabel);
            this.Controls.Add(firstNumberTextBox);
            this.Controls.Add(secondNumberLabel);
            this.Controls.Add(secondNumberTextBox);
            this.Controls.Add(operationComboBox);
            this.Controls.Add(calculateButton);
            this.Controls.Add(clearButton);
            this.Controls.Add(resultLabel);
            this.Controls.Add(historyListBox);
            this.Controls.Add(darkModeCheckBox);
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void TestButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Работает в новой ветке!");
        }
        private void CalculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(firstNumberTextBox.Text);
                double num2 = Convert.ToDouble(secondNumberTextBox.Text);
                double result = 0;
                string op = "";

                if (operationComboBox.SelectedItem.ToString() == "Сложение")
                {
                    result = num1 + num2;
                    op = "+";
                }
                else if (operationComboBox.SelectedItem.ToString() == "Вычитание")
                {
                    result = num1 - num2;
                    op = "-";
                }
                else if (operationComboBox.SelectedItem.ToString() == "Умножение")
                {
                    result = num1 * num2;
                    op = "*";
                }
                else if (operationComboBox.SelectedItem.ToString() == "Деление")
                {
                    if (num2 == 0)
                    {
                        MessageBox.Show("На ноль делить нельзя!");
                        return;
                    }
                    result = num1 / num2;
                    op = "/";
                }

                resultLabel.Text = "Результат: " + result.ToString();

                string historyItem = num1 + " " + op + " " + num2 + " = " + result;
                historyListBox.Items.Add(historyItem);
            }
            catch
            {
                MessageBox.Show("Введите числа правильно!");
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            firstNumberTextBox.Text = "";
            secondNumberTextBox.Text = "";
            resultLabel.Text = "Результат: ";
        }

        private void DarkModeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (darkModeCheckBox.Checked)
            {
                this.BackColor = Color.Black;
                titleLabel.ForeColor = Color.Yellow;
                firstNumberLabel.ForeColor = Color.White;
                secondNumberLabel.ForeColor = Color.White;
                resultLabel.BackColor = Color.Gray;
                resultLabel.ForeColor = Color.White;
                historyListBox.BackColor = Color.DarkGray;
                historyListBox.ForeColor = Color.Black;
            }
            else
            {
                this.BackColor = SystemColors.Control;
                titleLabel.ForeColor = Color.Blue;
                firstNumberLabel.ForeColor = SystemColors.ControlText;
                secondNumberLabel.ForeColor = SystemColors.ControlText;
                resultLabel.BackColor = SystemColors.Control;
                resultLabel.ForeColor = SystemColors.ControlText;
                historyListBox.BackColor = Color.White;
                historyListBox.ForeColor = SystemColors.ControlText;
            }
        }
    }
}