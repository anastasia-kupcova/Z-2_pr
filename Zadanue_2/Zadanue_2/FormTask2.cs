using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Zadanue_2
{
    public partial class FormTask2 : Form
    {
        private Random random = new Random();

        public FormTask2()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Проверка ввода размера массива
            if (!int.TryParse(txtSize.Text, out int size) || size <= 0)
            {
                MessageBox.Show("Введите корректный размер массива (целое положительное число).",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSize.Focus();
                return;
            }

            // Создание и заполнение массива
            int[] array = new int[size];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(1, 101); // числа от 1 до 100
            }

            // Отображение массива
            DisplayArray(array);

            // Поиск максимума и минимума
            FindMinMax(array);
        }

        private void DisplayArray(int[] array)
        {
            // Очищаем предыдущее содержимое
            flowLayoutPanel.Controls.Clear();

            // Создаем Label для каждого элемента массива
            for (int i = 0; i < array.Length; i++)
            {
                Label lbl = new Label();
                lbl.Text = array[i].ToString();
                lbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
                lbl.AutoSize = false;
                lbl.Size = new System.Drawing.Size(50, 30);
                lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.BackColor = System.Drawing.Color.LightBlue;
                lbl.Margin = new Padding(2);

                // Добавляем подсказку с индексом
                toolTip.SetToolTip(lbl, $"Индекс: {i}");

                flowLayoutPanel.Controls.Add(lbl);
            }

            // Обновляем информацию о размере
            lblArraySize.Text = $"Размер массива: {array.Length}";
        }

        private void FindMinMax(int[] array)
        {
            if (array.Length == 0) return;

            int minValue = array[0];
            int maxValue = array[0];
            int minIndex = 0;
            int maxIndex = 0;

            // Поиск минимума и максимума
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < minValue)
                {
                    minValue = array[i];
                    minIndex = i;
                }
                if (array[i] > maxValue)
                {
                    maxValue = array[i];
                    maxIndex = i;
                }
            }

            // Выделение цветом минимального и максимального элементов
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                if (i == minIndex)
                {
                    flowLayoutPanel.Controls[i].BackColor = System.Drawing.Color.LightGreen;
                }
                else if (i == maxIndex)
                {
                    flowLayoutPanel.Controls[i].BackColor = System.Drawing.Color.LightCoral;
                }
            }

            // Отображение результатов
            lblMinResult.Text = $"Минимальный элемент: {minValue} (индекс {minIndex})";
            lblMaxResult.Text = $"Максимальный элемент: {maxValue} (индекс {maxIndex})";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSize.Text = "";
            flowLayoutPanel.Controls.Clear();
            lblArraySize.Text = "Размер массива:";
            lblMinResult.Text = "Минимальный элемент:";
            lblMaxResult.Text = "Максимальный элемент:";
            txtSize.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSize_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры и клавишу Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}