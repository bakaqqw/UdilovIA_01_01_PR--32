using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace UdilovIA_01_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // Валидация обязательных полей
        private bool ValidateInput()
        {
            
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название продукта");
                return false;
            }

            if (!double.TryParse(txtBelki.Text, out double protein))
            {
                MessageBox.Show("Введите корректное количество белков (≥ 0)");
                return false;
            }

            if (!double.TryParse(txtUglevodi.Text, out double carbs) || carbs < 0)
            {
                MessageBox.Show("Введите корректное количество углеводов (≥ 0)");
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                
                if (!double.TryParse(txtZiri.Text, out double fat) || fat < 0)
                {
                    MessageBox.Show("Введите корректное количество жиров (≥ 0)");
                    return;
                }

                string productName = txtName.Text;
                double belki = double.Parse(txtBelki.Text);
                double uglevodi = double.Parse(txtUglevodi.Text);

                // Продукт с жирами
                Products foodWithFat = new Products(productName, belki, uglevodi, fat);
                string result = foodWithFat.GetInfo();

                // Добавляем в ListBox
                listBoxResults.Items.Add($"Рассчёт с жирами: ");
               

                // Разбиваем результат на строки и добавляем в ListBox
                string[] resultLines = result.Split('\n');
                foreach (string line in resultLines)
                {
                    listBoxResults.Items.Add($"  {line}");
                }


                // Прокручиваем к последнему элементу
                listBoxResults.TopIndex = listBoxResults.Items.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

        }
        

        private void btnCalcul2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                string productName = txtName.Text;
                double belki = double.Parse(txtBelki.Text);
                double uglevodi = double.Parse(txtUglevodi.Text);

                // Базовый продукт (без жиров)
                Food food = new Food(productName, belki, uglevodi);
                string result = food.GetInfo();

                // Добавляем в ListBox
                listBoxResults.Items.Add($"расчёт без жиров: ");

                // результат на строки и добавляем в ListBox
                string[] resultLines = result.Split('\n');
                foreach (string line in resultLines)
                {
                    listBoxResults.Items.Add($"  {line}");
                }

                // Добавляем разделитель
                listBoxResults.Items.Add("".PadRight(50, '-'));

                // Прокручиваем к последнему элементу
                listBoxResults.TopIndex = listBoxResults.Items.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtBelki.Clear();
            txtUglevodi.Clear();
            txtZiri.Clear();
            listBoxResults.Items.Clear();
        }
    }
}
