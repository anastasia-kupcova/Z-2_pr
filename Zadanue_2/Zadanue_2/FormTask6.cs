using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace Zadanue_2
{
    public partial class FormTask6 : Form
    {
        private int[] numbers;

        public FormTask6()
        {
            InitializeComponent();
            InitializeInputFields();
        }

        private void InitializeInputFields()
        {
            // Устанавливаем начальные значения для полей ввода
            txtNumber0.Text = "1";
            txtNumber1.Text = "2";
            txtNumber2.Text = "3";
            txtNumber3.Text = "2";
            txtNumber4.Text = "1";
            txtNumber5.Text = "4";
            txtNumber6.Text = "5";
            txtNumber7.Text = "2";
            txtNumber8.Text = "3";
            txtNumber9.Text = "1";
        }

        private void btnCreateArray_Click(object sender, EventArgs e)
        {
            // Создаем массив из 10 элементов
            numbers = new int[10];
            System.Windows.Forms.TextBox[] inputBoxes = {
                txtNumber0, txtNumber1, txtNumber2, txtNumber3, txtNumber4,
                txtNumber5, txtNumber6, txtNumber7, txtNumber8, txtNumber9
            };

            bool isValid = true;

            // Чтение значений из полей ввода
            for (int i = 0; i < inputBoxes.Length; i++)
            {
                if (!int.TryParse(inputBoxes[i].Text, out numbers[i]))
                {
                    MessageBox.Show($"Ошибка в поле {i + 1}. Введите целое число.",
                        "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    inputBoxes[i].Focus();
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                // Отображаем массив
                DisplayArray(numbers, flowLayoutArray, Color.LightBlue);

                // Подсчитываем дубликаты
                CountDuplicates(numbers);
            }
        }

        private void DisplayArray(int[] array, FlowLayoutPanel panel, Color backColor)
        {
            // Очищаем предыдущее содержимое
            panel.Controls.Clear();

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
                lbl.BackColor = Color.White;
                lbl.Margin = new Padding(3);

                // Добавляем подсказку с индексом
                toolTip.SetToolTip(lbl, $"Индекс: {i}");

                panel.Controls.Add(lbl);
            }
        }

        private void CountDuplicates(int[] array)
        {
            // Очищаем список результатов
            listBoxResults.Items.Clear();

            // Создаем список для хранения уже обработанных чисел
            List<int> processedNumbers = new List<int>();

            // Проходим по всем элементам массива
            for (int i = 0; i < array.Length; i++)
            {
                int currentNumber = array[i];

                // Если число уже обработано, пропускаем
                if (processedNumbers.Contains(currentNumber))
                    continue;

                // Считаем количество вхождений текущего числа
                int count = 0;
                for (int j = 0; j < array.Length; j++)
                {
                    if (array[j] == currentNumber)
                    {
                        count++;
                    }
                }

                // Добавляем число в список обработанных
                processedNumbers.Add(currentNumber);

                // Формируем строку результата
                string resultLine;
                if (count == 1)
                {
                    resultLine = $"Число {currentNumber} встречается 1 раз";
                }
                else if (count >= 2 && count <= 4)
                {
                    resultLine = $"Число {currentNumber} встречается {count} раза";
                }
                else
                {
                    resultLine = $"Число {currentNumber} встречается {count} раз";
                }

                // Добавляем в список результатов
                listBoxResults.Items.Add(resultLine);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Очищаем все поля ввода
            txtNumber0.Text = "0";
            txtNumber1.Text = "0";
            txtNumber2.Text = "0";
            txtNumber3.Text = "0";
            txtNumber4.Text = "0";
            txtNumber5.Text = "0";
            txtNumber6.Text = "0";
            txtNumber7.Text = "0";
            txtNumber8.Text = "0";
            txtNumber9.Text = "0";

            // Очищаем панель с массивом
            flowLayoutArray.Controls.Clear();

            // Очищаем список результатов
            listBoxResults.Items.Clear();

            // Обнуляем массив
            numbers = null;

            // Устанавливаем фокус на первое поле
            txtNumber0.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только цифры и знак минус (для отрицательных чисел)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            // Разрешаем только один знак минус в начале
            if (e.KeyChar == '-' && ((System.Windows.Forms.TextBox)sender).SelectionStart != 0)
            {
                e.Handled = true;
            }
        }
    }
}