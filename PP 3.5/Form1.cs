using System;
using System.Windows.Forms;

namespace PP_3._5
{
    public partial class Form1 : Form
    {
        private NumericUpDown numBirthYear;
        private NumericUpDown numCurrentYear;
        private Button btnCalculate;
        private Label lblResult;
        private ListBox lstHistory;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
            CalculateAge(1990, 2024);
            CalculateAge(2005, 2024);
        }

        private void SetupUI()
        {
            this.Text = "Калькулятор возраста";
            this.Size = new System.Drawing.Size(450, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblBirth = new Label
            {
                Text = "Год рождения:",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(100, 25)
            };

            numBirthYear = new NumericUpDown
            {
                Location = new System.Drawing.Point(130, 18),
                Size = new System.Drawing.Size(100, 25),
                Minimum = 1900,
                Maximum = 2024,
                Value = 1990
            };

            Label lblCurrent = new Label
            {
                Text = "Текущий год:",
                Location = new System.Drawing.Point(20, 55),
                Size = new System.Drawing.Size(100, 25)
            };

            numCurrentYear = new NumericUpDown
            {
                Location = new System.Drawing.Point(130, 53),
                Size = new System.Drawing.Size(100, 25),
                Minimum = 1900,
                Maximum = 2100,
                Value = 2024
            };

            btnCalculate = new Button
            {
                Text = "Рассчитать возраст",
                Location = new System.Drawing.Point(250, 35),
                Size = new System.Drawing.Size(150, 35)
            };
            btnCalculate.Click += BtnCalculate_Click;

            GroupBox grpResult = new GroupBox
            {
                Text = "Результат",
                Location = new System.Drawing.Point(20, 95),
                Size = new System.Drawing.Size(380, 60)
            };

            lblResult = new Label
            {
                Text = "Ожидание ввода...",
                Location = new System.Drawing.Point(10, 20),
                Size = new System.Drawing.Size(360, 30),
                Font = new System.Drawing.Font("Arial", 11, System.Drawing.FontStyle.Bold),
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            };
            grpResult.Controls.Add(lblResult);

            Label lblHistory = new Label
            {
                Text = "История расчетов:",
                Location = new System.Drawing.Point(20, 165),
                Size = new System.Drawing.Size(200, 20)
            };

            lstHistory = new ListBox
            {
                Location = new System.Drawing.Point(20, 190),
                Size = new System.Drawing.Size(380, 100)
            };

            Button btnClear = new Button
            {
                Text = "Очистить историю",
                Location = new System.Drawing.Point(250, 300),
                Size = new System.Drawing.Size(150, 25)
            };
            btnClear.Click += (s, e) => lstHistory.Items.Clear();

            this.Controls.AddRange(new Control[] {
                lblBirth, numBirthYear, lblCurrent, numCurrentYear,
                btnCalculate, grpResult, lblHistory, lstHistory, btnClear
            });
        }

        private void CalculateAge(int birthYear, int currentYear)
        {
            int age = currentYear - birthYear;
            string result = $"Возраст: {age} лет (род. {birthYear}, сейчас {currentYear})";
            lstHistory.Items.Add(result);
        }

        private int CalculateAgeLambda(int birthYear, int currentYear) => currentYear - birthYear;

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            int birthYear = (int)numBirthYear.Value;
            int currentYear = (int)numCurrentYear.Value;

            if (birthYear > currentYear)
            {
                MessageBox.Show("Год рождения не может быть больше текущего года!", "Ошибка");
                return;
            }

            CalculateAge(birthYear, currentYear);

            int age = currentYear - birthYear;
            lblResult.Text = $"Возраст: {age} лет";

            int ageLambda = CalculateAgeLambda(birthYear, currentYear);
            if (age != ageLambda)
            {
                MessageBox.Show("Ошибка в методах расчета!");
            }
        }
    }
}