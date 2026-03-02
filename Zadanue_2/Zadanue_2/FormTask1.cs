using System;
using System.Windows.Forms;

namespace Zadanue_2
{
    public partial class FormTask1 : Form
    {
        private TextBox[] textBoxes;

        public FormTask1()
        {
            InitializeComponent();
            InitializeTextBoxes();
        }

        private void InitializeTextBoxes()
        {
            // Создаем массив для удобного доступа к TextBox'ам
            textBoxes = new TextBox[]
            {
                txtNumber0, txtNumber1, txtNumber2, txtNumber3, txtNumber4,
                txtNumber5, txtNumber6, txtNumber7, txtNumber8, txtNumber9
            };

            // Устанавливаем начальные значения
            for (int i = 0; i < textBoxes.Length; i++)
            {
                textBoxes[i].Text = "0";
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int[] numbers = new int[10];
            bool isValid = true;

            // Проверка ввода и заполнение массива
            for (int i = 0; i < textBoxes.Length; i++)
            {
                if (!int.TryParse(textBoxes[i].Text, out numbers[i]))
                {
                    MessageBox.Show($"Ошибка в поле {i + 1}. Введите целое число.",
                        "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxes[i].Focus();
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                // Вычисление суммы
                int sum = 0;
                for (int i = 0; i < numbers.Length; i++)
                {
                    sum += numbers[i];
                }

                // Вывод результата
                lblResult.Text = $"Сумма всех элементов: {sum}";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (TextBox tb in textBoxes)
            {
                tb.Text = "0";
            }
            lblResult.Text = "";
            txtNumber0.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}