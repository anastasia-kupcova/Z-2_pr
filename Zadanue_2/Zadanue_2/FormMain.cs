using System;
using System.Windows.Forms;

namespace Zadanue_2
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            LoadTasks();
        }

        private void LoadTasks()
        {
            listBoxTasks.Items.Clear();
            listBoxTasks.Items.AddRange(new object[]
            {
                "Задача 1: Сумма элементов массива",
                "Задача 2: Поиск максимума и минимума",
                "Задача 3: Подсчет четных и нечетных",
                "Задача 4: Реверс массива",
                "Задача 5: Сдвиг элементов",
                "Задача 6: Подсчет дубликатов"
            });
            listBoxTasks.SelectedIndex = 0;
        }

        private void btnOpenTask_Click(object sender, EventArgs e)
        {
            if (listBoxTasks.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите задачу из списка!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form taskForm = null;

            switch (listBoxTasks.SelectedIndex)
            {
                case 0:
                    taskForm = new FormTask1();
                    break;
                case 1:
                    taskForm = new FormTask2();
                    break;
                case 2:
                    taskForm = new FormTask3();
                    break;
                case 3:
                    taskForm = new FormTask4();
                    break;
                case 4:
                    taskForm = new FormTask5();
                    break;
                case 5:
                    taskForm = new FormTask6();
                    break;
            }

            if (taskForm != null)
            {
                taskForm.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}