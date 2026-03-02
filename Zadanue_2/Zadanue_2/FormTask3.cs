using System;
using System.Windows.Forms;
using System.Drawing;

namespace Zadanue_2
{
    public partial class FormTask3 : Form
    {
        private Random random = new Random();
        private int[] array;

        public FormTask3()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            // Создание массива из 15 элементов
            array = new int[15];

            // Заполнение случайными числами от 10 до 50
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(10, 51); // 10-50 включительно
            }

            // Отображение массива
            DisplayArray(array);

            // Подсчет четных и нечетных
            CountEvenOdd(array);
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
                lbl.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                lbl.AutoSize = false;
                lbl.Size = new Size(50, 40);
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.Margin = new Padding(3);

                // Определяем цвет в зависимости от четности
                if (array[i] % 2 == 0)
                {
                    lbl.BackColor = Color.LightGreen; // Четные - зеленые
                }
                else
                {
                    lbl.BackColor = Color.LightCoral; // Нечетные - красные
                }

                // Добавляем подсказку
                toolTip.SetToolTip(lbl, $"Индекс: {i}, Число: {array[i]}");

                flowLayoutPanel.Controls.Add(lbl);
            }
        }

        private void CountEvenOdd(int[] array)
        {
            int evenCount = 0;
            int oddCount = 0;

            // Используем foreach для подсчета
            foreach (int number in array)
            {
                if (number % 2 == 0)
                {
                    evenCount++;
                }
                else
                {
                    oddCount++;
                }
            }

            // Отображение результатов
            lblEvenCount.Text = $"Четных чисел: {evenCount}";
            lblOddCount.Text = $"Нечетных чисел: {oddCount}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            array = null;
            flowLayoutPanel.Controls.Clear();
            lblEvenCount.Text = "Четных чисел: 0";
            lblOddCount.Text = "Нечетных чисел: 0";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}