using System;
using System.Windows.Forms;

namespace trpo_lab5
{
    public partial class Form1 : Form
    {
        private TextBox txtA;
        private TextBox txtB;
        private Button btnAdd;
        private Label lblResult;

        public Form1()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Калькулятор TRPO";
            this.Size = new System.Drawing.Size(400, 250);
            this.BackColor = System.Drawing.Color.LightGray;
            txtA = new TextBox { Location = new System.Drawing.Point(50, 50), Size = new System.Drawing.Size(100, 20) };
            txtB = new TextBox { Location = new System.Drawing.Point(200, 50), Size = new System.Drawing.Size(100, 20) };
            btnAdd = new Button { Text = "Сложить", Location = new System.Drawing.Point(150, 100), Size = new System.Drawing.Size(80, 30) };
            lblResult = new Label { Text = "Результат: ", Location = new System.Drawing.Point(50, 150), Size = new System.Drawing.Size(300, 30) };

            btnAdd.Click += BtnAdd_Click;

            this.Controls.Add(txtA);
            this.Controls.Add(txtB);
            this.Controls.Add(btnAdd);
            this.Controls.Add(lblResult);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double sum = a + b;
                lblResult.Text = $"Результат: {a} + {b} = {sum}";
            }
            catch
            {
                lblResult.Text = "Ошибка: введите числа";
            }
        }
    }
// функция для умножения двух чисел по кнопке

}