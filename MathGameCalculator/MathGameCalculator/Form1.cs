using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace MathGameCalculator
{
    public partial class Form1 : Form
    {
        private double result = 0;
        private string operation = "";
        private bool isOperationPerformed = false;
        private string currentTheme = "Purple"; // Начальная тема

        public Form1()
        {
            InitializeComponent();
            textBoxDisplay.Text = "0";
            ApplyTheme(); // Применяем начальную тему при запуске
        }

        private void button_Click(object sender, EventArgs e)
        {
            if ((textBoxDisplay.Text == "0") || (isOperationPerformed))
            {
                textBoxDisplay.Clear();
            }

            isOperationPerformed = false;
            Button button = (Button)sender;

            if (button.Text == ".")
            {
                if (!textBoxDisplay.Text.Contains("."))
                {
                    textBoxDisplay.Text += button.Text;
                }
            }
            else
            {
                textBoxDisplay.Text += button.Text;
            }
        }

        //  (+, -, *, /)
        private void operator_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            operation = button.Text;
            result = double.Parse(textBoxDisplay.Text);
            isOperationPerformed = true;
        }

        //  "="
        private void buttonEquals_Click(object sender, EventArgs e)
        {
            if (!isOperationPerformed)
            {
                try
                {
                    double currentValue = double.Parse(textBoxDisplay.Text);

                    switch (operation)
                    {
                        case "+":
                            result += currentValue;
                            break;
                        case "-":
                            result -= currentValue;
                            break;
                        case "*":
                            result *= currentValue;
                            break;
                        case "/":
                            if (currentValue != 0)
                            {
                                result /= currentValue;
                            }
                            else
                            {
                                MessageBox.Show("Деление на ноль невозможно.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                textBoxDisplay.Text = "0";
                                result = 0;
                                operation = "";
                                return;
                            }
                            break;
                        default:
                            break;
                    }
                    textBoxDisplay.Text = result.ToString();
                    operation = "";
                    isOperationPerformed = true;
                }
                catch (FormatException)
                {
                    MessageBox.Show("Некорректный ввод. Пожалуйста, введите числа.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxDisplay.Text = "0";
                    result = 0;
                    operation = "";
                }
                catch (OverflowException)
                {
                    MessageBox.Show("Число слишком велико или мало для обработки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxDisplay.Text = "0";
                    result = 0;
                    operation = "";
                }
            }
        }

        // (Очистка)
        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Text = "0";
            result = 0;
            operation = "";
            isOperationPerformed = false;
        }

        //  "Сохранить"
        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(saveFileDialog.FileName, textBoxDisplay.Text);
                    MessageBox.Show("Результат сохранен успешно.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // "Загрузить"
        private void buttonLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    textBoxDisplay.Text = File.ReadAllText(openFileDialog.FileName);
                    result = double.Parse(textBoxDisplay.Text);
                    isOperationPerformed = false;
                    MessageBox.Show("Результат загружен успешно.", "Загрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Некорректный формат файла. Пожалуйста, загрузите текстовый файл с числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxDisplay.Text = "0";
                    result = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // "Сменить тему"
        private void buttonChangeColor_Click(object sender, EventArgs e)
        {
            if (currentTheme == "Purple")
            {
                currentTheme = "Blue";
            }
            else
            {
                currentTheme = "Purple";
            }
            ApplyTheme();
        }

        // цвета
        private void ApplyTheme()
        {
            if (currentTheme == "Purple")
            {
                this.BackColor = Color.Indigo;
                textBoxDisplay.BackColor = Color.Lavender;
                textBoxDisplay.ForeColor = Color.DarkSlateBlue;

                foreach (Control control in this.Controls)
                {
                    if (control is Button)
                    {
                        control.BackColor = Color.MediumPurple;
                        control.ForeColor = Color.White;
                    }
                }
            }
            else // Синяя тема
            {
                this.BackColor = Color.DarkSlateGray;
                textBoxDisplay.BackColor = Color.AliceBlue;
                textBoxDisplay.ForeColor = Color.MidnightBlue;

                foreach (Control control in this.Controls)
                {
                    if (control is Button)
                    {
                        control.BackColor = Color.SteelBlue;
                        control.ForeColor = Color.White;
                    }
                }
            }
        }

        private void button0_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button1_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button2_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button3_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button4_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button5_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button6_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button7_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button8_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void button9_Click(object sender, EventArgs e) { button_Click(sender, e); }
        private void buttonAdd_Click(object sender, EventArgs e) { operator_Click(sender, e); }
        private void buttonSubtract_Click(object sender, EventArgs e) { operator_Click(sender, e); }
        private void buttonMultiply_Click(object sender, EventArgs e) { operator_Click(sender, e); }
        private void button10_Click(object sender, EventArgs e) { operator_Click(sender, e); } // Это кнопка "/"

        private void textBoxDisplay_TextChanged(object sender, EventArgs e) { }
    }
}