using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExpsenseTracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBoxCategory.Items.Add("Food");
            comboBoxCategory.Items.Add("Entertainment");
            comboBoxCategory.Items.Add("Bills");
            comboBoxCategory.Items.Add("Transport");
            comboBoxCategory.Items.Add("Other");

            comboBoxCategory.SelectedIndex = 0;
            loadExpensesFromFile();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void addexpense_Click(object sender, EventArgs e)
        {
            string description = textBoxItem.Text;
            string amountText = textBoxAmount.Text;
            double decimalAmount = 0.00d;

            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Enter Description as an amount");
                return;
            }
            if(!double.TryParse(amountText, out decimalAmount))
            {
                MessageBox.Show("Enter a valid amount!");
                return;
            }
            string category = comboBoxCategory.SelectedItem.ToString();
            string expense = $"{category} | {description} -£{decimalAmount:F2}";
            listBoxExpenseList.Items.Add(expense);

            textBoxAmount.Clear();
            textBoxItem.Clear();
            SaveExpensesToFile();
        }
        private void totalExpenseBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void amountText_TextChanged(object sender, EventArgs e)
        {

        }

        private void allexpenses_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void remove_Click(object sender, EventArgs e)
        {
            if(listBoxExpenseList.SelectedItem != null)
            {
                listBoxExpenseList.Items.Remove(listBoxExpenseList.SelectedItem);
            }
            else
            {
                MessageBox.Show("Select and expense to remove");
            }
            SaveExpensesToFile();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double total = 0.00;
            foreach (var item in listBoxExpenseList.Items)
            {
                string expense = item.ToString();

                int poundIndex = expense.LastIndexOf('£');
                if (poundIndex >= 0)
                {
                    string amountPart = expense.Substring(poundIndex + 1);

                    if (double.TryParse(amountPart, out double amount))
                    {
                        total += amount;
                    }
                }
            }
            totalExpenseBox.Items.Clear();
            totalExpenseBox.Items.Add($"Total: £{total:F2}");
        }
        private void SaveExpensesToFile()
        {
            List<string> expenses = new List<string>();

            foreach(var item in listBoxExpenseList.Items)
            {
                expenses.Add(item.ToString());
            }
            System.IO.File.WriteAllLines("expenses.txt", expenses);
        }
        private void loadExpensesFromFile()
        {
            if (System.IO.File.Exists("expenses.txt"))
            {
                string[] lines = System.IO.File.ReadAllLines("expenses.txt");
                listBoxExpenseList.Items.Clear();

                foreach(string line in lines)
                {
                    listBoxExpenseList.Items.Add(line);
                }
            }
        }
    }
}
