using System;
using System.Windows.Forms;
using System.Drawing;

namespace Zadanue_2
{
    public partial class FormTask5 : Form
    {
        private int[] originalArray;
        private int[] shiftedArray;

        public FormTask5()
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
            txtNumber3.Text = "4";
            txtNumber4.Text = "5";
        }

        private void btnCreateArray_Click(object sender, EventArgs e)
        {
            // Создаем массив из 5 элементов
            originalArray = new int[5];
            System.Windows.Forms.TextBox[] inputBoxes = { txtNumber0, txtNumber1, txtNumber2, txtNumber3, txtNumber4 };

            bool isValid = true;

            // Чтение значений из полей ввода
            for (int i = 0; i < inputBoxes.Length; i++)
            {
                if (!int.TryParse(inputBoxes[i].Text, out originalArray[i]))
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
                // Отображаем исходный массив
                DisplayArray(originalArray, flowLayoutOriginal, Color.LightBlue);

                // Выполняем циклический сдвиг вправо
                ShiftArrayRight();

                // Отображаем сдвинутый массив
                DisplayArray(shiftedArray, flowLayoutShifted, Color.LightGreen);
            }
        }

        private void ShiftArrayRight()
        {
            // Создаем копию исходного массива
            shiftedArray = new int[originalArray.Length];

            // Выполняем циклический сдвиг вправо
            for (int i = 0; i < originalArray.Length; i++)
            {
                // Новый индекс = (старый индекс + 1) % размер массива
                int newIndex = (i + 1) % originalArray.Length;
                shiftedArray[newIndex] = originalArray[i];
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
                lbl.Size = new Size(60, 40);
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.BackColor = backColor;
                lbl.Margin = new Padding(5);

                // Добавляем подсказку с индексом
                toolTip.SetToolTip(lbl, $"Индекс: {i}");

                panel.Controls.Add(lbl);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Очищаем поля ввода и устанавливаем значения по умолчанию
            txtNumber0.Text = "";
            txtNumber1.Text = "";
            txtNumber2.Text = "";
            txtNumber3.Text = "";
            txtNumber4.Text = "";

            // Очищаем панели с отображением массивов
            flowLayoutOriginal.Controls.Clear();
            flowLayoutShifted.Controls.Clear();

            // Обнуляем массивы
            originalArray = null;
            shiftedArray = null;

            // Устанавливаем фокус на первое поле ввода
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