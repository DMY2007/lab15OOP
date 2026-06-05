using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Lab15OOP
{
    public partial class Form1 : Form
    {
        private ComboBox comboBoxTask;
        private TextBox textBoxInput;
        private Button buttonCalculate;
        private Label labelInfo;
        private Label labelResult;

        public Form1()
        {
            CreateInterface();
        }

        private void CreateInterface()
        {
            Text = "Лабораторна робота №15 - Варіант 8";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Size = new Size(760, 540);
            Font = new Font("Tahoma", 9);

            Label labelTitle = new Label();
            labelTitle.Text = "Лабораторна робота №15\nВаріант 8";
            labelTitle.Location = new Point(20, 15);
            labelTitle.Size = new Size(700, 45);
            labelTitle.Font = new Font("Tahoma", 12, FontStyle.Bold);
            Controls.Add(labelTitle);

            Label labelChoose = new Label();
            labelChoose.Text = "Оберіть завдання:";
            labelChoose.Location = new Point(20, 75);
            labelChoose.Size = new Size(160, 25);
            Controls.Add(labelChoose);

            comboBoxTask = new ComboBox();
            comboBoxTask.Location = new Point(180, 72);
            comboBoxTask.Size = new Size(530, 25);
            comboBoxTask.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTask.Items.Add("1. Обчислення виразу");
            comboBoxTask.Items.Add("2. Отримати a8 та a10 множенням");
            comboBoxTask.Items.Add("3. Перевірка взаємно протилежних чисел");
            comboBoxTask.Items.Add("4. Знайти номер числа, яке відрізняється");
            comboBoxTask.Items.Add("5. День року -> число і місяць");
            comboBoxTask.Items.Add("6. Перетворення послідовності чисел");
            comboBoxTask.Items.Add("7. Перетворення рядка із символом *");
            comboBoxTask.SelectedIndex = 0;
            comboBoxTask.SelectedIndexChanged += comboBoxTask_SelectedIndexChanged;
            Controls.Add(comboBoxTask);

            labelInfo = new Label();
            labelInfo.Location = new Point(20, 115);
            labelInfo.Size = new Size(700, 80);
            Controls.Add(labelInfo);

            Label labelInput = new Label();
            labelInput.Text = "Введіть дані:";
            labelInput.Location = new Point(20, 210);
            labelInput.Size = new Size(160, 25);
            Controls.Add(labelInput);

            textBoxInput = new TextBox();
            textBoxInput.Location = new Point(180, 207);
            textBoxInput.Size = new Size(530, 25);
            textBoxInput.KeyPress += textBoxInput_KeyPress;
            textBoxInput.TextChanged += textBoxInput_TextChanged;
            Controls.Add(textBoxInput);

            buttonCalculate = new Button();
            buttonCalculate.Text = "Обчислити";
            buttonCalculate.Location = new Point(180, 250);
            buttonCalculate.Size = new Size(130, 35);
            buttonCalculate.Click += buttonCalculate_Click;
            Controls.Add(buttonCalculate);

            labelResult = new Label();
            labelResult.Text = "Результат:";
            labelResult.Location = new Point(20, 310);
            labelResult.Size = new Size(700, 160);
            labelResult.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(labelResult);

            ShowTaskInfo();
        }

        private void comboBoxTask_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxInput.Clear();
            labelResult.Text = "Результат:";
            ShowTaskInfo();
        }

        private void ShowTaskInfo()
        {
            if (comboBoxTask.SelectedIndex == 0)
            {
                labelInfo.Text = "Завдання 1:\nОбчислити вираз: (1 - tg(x)) / ctg(x) + cos(x - y)\nВведення: x y";
            }
            else if (comboBoxTask.SelectedIndex == 1)
            {
                labelInfo.Text = "Завдання 2:\nДано a. Отримати a8 за три множення і a10 за чотири множення.\nВведення: a";
            }
            else if (comboBoxTask.SelectedIndex == 2)
            {
                labelInfo.Text = "Завдання 3:\nПеревірити, чи серед чисел a, b, c є хоча б одна пара взаємно протилежних.\nВведення: a b c";
            }
            else if (comboBoxTask.SelectedIndex == 3)
            {
                labelInfo.Text = "Завдання 4:\nЗ чотирьох чисел одне відрізняється від трьох інших. Знайти його номер.\nВведення: a1 a2 a3 a4";
            }
            else if (comboBoxTask.SelectedIndex == 4)
            {
                labelInfo.Text = "Завдання 5:\nЗа номером дня року вивести число і місяць.\nВведення: номер дня від 1 до 365";
            }
            else if (comboBoxTask.SelectedIndex == 5)
            {
                labelInfo.Text = "Завдання 6:\nПослідовність дійсних чисел: якщо число >= 0, множимо на квадрат мінімального; якщо < 0 — на квадрат максимального.\nВведення: числа через пробіл";
            }
            else
            {
                labelInfo.Text = "Завдання 7:\nВилучити кожний символ '*' і повторити кожний символ, відмінний від '*'.\nВведення: будь-який рядок";
            }
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {
            labelResult.Text = "Результат:";
        }

        private void textBoxInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (comboBoxTask.SelectedIndex == 6)
            {
                return;
            }

            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            if (e.KeyChar == '-' || e.KeyChar == ',' || e.KeyChar == '.' || e.KeyChar == ' ')
            {
                return;
            }

            if (char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    buttonCalculate.Focus();
                }

                return;
            }

            e.Handled = true;
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxTask.SelectedIndex == 0)
                {
                    Task1();
                }
                else if (comboBoxTask.SelectedIndex == 1)
                {
                    Task2();
                }
                else if (comboBoxTask.SelectedIndex == 2)
                {
                    Task3();
                }
                else if (comboBoxTask.SelectedIndex == 3)
                {
                    Task4();
                }
                else if (comboBoxTask.SelectedIndex == 4)
                {
                    Task5();
                }
                else if (comboBoxTask.SelectedIndex == 5)
                {
                    Task6();
                }
                else
                {
                    Task7();
                }
            }
            catch
            {
                MessageBox.Show("Перевірте правильність введених даних.", "Помилка");
            }
        }

        private string[] GetParts()
        {
            return textBoxInput.Text.Replace('.', ',').Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        private void Task1()
        {
            string[] parts = GetParts();

            if (parts.Length != 2)
            {
                MessageBox.Show("Потрібно ввести два числа: x y");
                return;
            }

            double x = Convert.ToDouble(parts[0]);
            double y = Convert.ToDouble(parts[1]);

            double tan = Math.Tan(x);

            if (tan == 0)
            {
                MessageBox.Show("Помилка: ctg(x) не існує, бо tg(x) = 0.");
                return;
            }

            double ctg = 1 / tan;

            if (ctg == 0)
            {
                MessageBox.Show("Помилка: ділення на нуль.");
                return;
            }

            double result = (1 - tan) / ctg + Math.Cos(x - y);

            labelResult.Text = "Результат:\n" +
                               "x = " + x + "\n" +
                               "y = " + y + "\n" +
                               "Значення виразу = " + result.ToString("F4");
        }

        private void Task2()
        {
            string[] parts = GetParts();

            if (parts.Length != 1)
            {
                MessageBox.Show("Потрібно ввести одне число: a");
                return;
            }

            double a = Convert.ToDouble(parts[0]);

            double a2 = a * a;
            double a4 = a2 * a2;
            double a8 = a4 * a4;
            double a10 = a8 * a2;

            labelResult.Text = "Результат:\n" +
                               "a = " + a + "\n" +
                               "a8 = " + a8.ToString("F4") + "\n" +
                               "a10 = " + a10.ToString("F4");
        }

        private void Task3()
        {
            string[] parts = GetParts();

            if (parts.Length != 3)
            {
                MessageBox.Show("Потрібно ввести три числа: a b c");
                return;
            }

            double a = Convert.ToDouble(parts[0]);
            double b = Convert.ToDouble(parts[1]);
            double c = Convert.ToDouble(parts[2]);

            bool result = (a == -b) || (a == -c) || (b == -c);

            labelResult.Text = "Результат:\n" +
                               "a = " + a + ", b = " + b + ", c = " + c + "\n" +
                               "Є пара взаємно протилежних чисел: " + result;
        }

        private void Task4()
        {
            string[] parts = GetParts();

            if (parts.Length != 4)
            {
                MessageBox.Show("Потрібно ввести чотири числа: a1 a2 a3 a4");
                return;
            }

            double a1 = Convert.ToDouble(parts[0]);
            double a2 = Convert.ToDouble(parts[1]);
            double a3 = Convert.ToDouble(parts[2]);
            double a4 = Convert.ToDouble(parts[3]);

            int n;

            if (a1 == a2 && a1 == a3)
            {
                n = 4;
            }
            else if (a1 == a2 && a1 == a4)
            {
                n = 3;
            }
            else if (a1 == a3 && a1 == a4)
            {
                n = 2;
            }
            else
            {
                n = 1;
            }

            labelResult.Text = "Результат:\n" +
                               "Відрізняється число з номером: " + n;
        }

        private void Task5()
        {
            string[] parts = GetParts();

            if (parts.Length != 1)
            {
                MessageBox.Show("Потрібно ввести номер дня року.");
                return;
            }

            int day = Convert.ToInt32(parts[0]);

            if (day < 1 || day > 365)
            {
                MessageBox.Show("Номер дня має бути від 1 до 365.");
                return;
            }

            int[] daysInMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] months = {
                "січня", "лютого", "березня", "квітня",
                "травня", "червня", "липня", "серпня",
                "вересня", "жовтня", "листопада", "грудня"
            };

            int month = 0;
            int currentDay = day;

            while (currentDay > daysInMonth[month])
            {
                currentDay -= daysInMonth[month];
                month++;
            }

            labelResult.Text = "Результат:\n" +
                               day + "-й день року — це " +
                               currentDay + " " + months[month] + ".";
        }

        private void Task6()
        {
            string[] parts = GetParts();

            if (parts.Length == 0)
            {
                MessageBox.Show("Введіть послідовність чисел через пробіл.");
                return;
            }

            double[] array = new double[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                array[i] = Convert.ToDouble(parts[i]);
            }

            double min = array[0];
            double max = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                {
                    min = array[i];
                }

                if (array[i] > max)
                {
                    max = array[i];
                }
            }

            double minSquare = min * min;
            double maxSquare = max * max;

            StringBuilder result = new StringBuilder();

            result.AppendLine("Результат:");
            result.AppendLine("Мінімальний елемент = " + min);
            result.AppendLine("Максимальний елемент = " + max);
            result.AppendLine("Нова послідовність:");

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] >= 0)
                {
                    array[i] = array[i] * minSquare;
                }
                else
                {
                    array[i] = array[i] * maxSquare;
                }

                result.Append(array[i].ToString("F2") + " ");
            }

            labelResult.Text = result.ToString();
        }

        private void Task7()
        {
            string text = textBoxInput.Text;
            StringBuilder result = new StringBuilder();

            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] != '*')
                {
                    result.Append(text[i]);
                    result.Append(text[i]);
                }
            }

            labelResult.Text = "Результат:\n" + result.ToString();
        }
    }
}