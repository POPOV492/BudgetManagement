using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BudgetManagement
{
    public enum TransactionType
    {
        Доход,
        Расход
    }

    public class Transaction
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public DateTime Date { get; set; }

        public Transaction(string description, decimal amount, TransactionType type, DateTime date)
        {
            Description = description;
            Amount = amount;
            Type = type;
            Date = date;
        }
    }

    public class BudgetManager
    {
        public List<Transaction> Transactions { get; private set; }

        public decimal TotalBudget
        {
            get
            {
                return Transactions.Sum(t => t.Type == TransactionType.Доход ? t.Amount : -t.Amount);
            }
        }

        public BudgetManager()
        {
            Transactions = new List<Transaction>();
            LoadTransactions();
        }

        public void AddTransaction(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
            Transactions.Add(transaction);
            SaveTransactions();
        }

        public void RemoveTransaction(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
            Transactions.Remove(transaction);
            SaveTransactions();
        }

        public void UpdateTransaction(Transaction transaction, string newDescription, decimal newAmount, TransactionType newType)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
            transaction.Description = newDescription;
            transaction.Amount = newAmount;
            transaction.Type = newType;
            SaveTransactions();
        }

        private void SaveTransactions()
        {
            var lines = Transactions.Select(t =>
                $"{t.Description}|{t.Amount}|{(int)t.Type}|{t.Date:yyyy-MM-dd HH:mm:ss}");
            File.WriteAllLines("transactions.txt", lines);
        }

        private void LoadTransactions()
        {
            if (File.Exists("transactions.txt"))
            {
                var lines = File.ReadAllLines("transactions.txt");
                foreach (var line in lines)
                {
                    var parts = line.Split('|');
                    if (parts.Length == 4)
                    {
                        if (decimal.TryParse(parts[1], out decimal amount) &&
                            int.TryParse(parts[2], out int typeInt) &&
                            DateTime.TryParse(parts[3], out DateTime date))
                        {
                            Transactions.Add(new Transaction(parts[0], amount, (TransactionType)typeInt, date));
                        }
                    }
                }
            }
        }
    }

    public class BudgetForm : Form
    {
        private BudgetManager budgetManager;
        private TextBox descriptionTextBox;
        private TextBox amountTextBox;
        private ComboBox typeComboBox;
        private DateTimePicker datePicker;
        private Button addTransactionButton;
        private Button removeTransactionButton;
        private Button updateTransactionButton;
        private ListBox transactionsListBox;
        private Label totalBudgetLabel;

        public BudgetForm()
        {
            InitializeComponents();
            budgetManager = new BudgetManager();
            UpdateTransactionsList();
            UpdateTotalBudget();
        }

        private void InitializeComponents()
        {
            this.Text = "Управление бюджетом";
            this.Width = 600;
            this.Height = 500;
            this.StartPosition = FormStartPosition.CenterScreen;

            descriptionTextBox = new TextBox { Location = new System.Drawing.Point(10, 10), Width = 150 };
            amountTextBox = new TextBox { Location = new System.Drawing.Point(170, 10), Width = 100 };
            typeComboBox = new ComboBox { Location = new System.Drawing.Point(280, 10), Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
            typeComboBox.Items.Add("Доход");
            typeComboBox.Items.Add("Расход");
            typeComboBox.SelectedIndex = 0;
            datePicker = new DateTimePicker { Location = new System.Drawing.Point(390, 10), Width = 150, Format = DateTimePickerFormat.Short };
            addTransactionButton = new Button { Location = new System.Drawing.Point(10, 40), Text = "Добавить", Width = 100 };
            addTransactionButton.Click += AddTransactionButton_Click;
            removeTransactionButton = new Button { Location = new System.Drawing.Point(120, 40), Text = "Удалить", Width = 100 };
            removeTransactionButton.Click += RemoveTransactionButton_Click;
            updateTransactionButton = new Button { Location = new System.Drawing.Point(230, 40), Text = "Обновить", Width = 100 };
            updateTransactionButton.Click += UpdateTransactionButton_Click;
            transactionsListBox = new ListBox { Location = new System.Drawing.Point(10, 80), Width = 560, Height = 250 };
            totalBudgetLabel = new Label { Location = new System.Drawing.Point(10, 340), Width = 300, Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold), Text = "Общий бюджет: 0 руб." };

            this.Controls.AddRange(new Control[] {
                descriptionTextBox, amountTextBox, typeComboBox, datePicker,
                addTransactionButton, removeTransactionButton, updateTransactionButton,
                transactionsListBox, totalBudgetLabel
            });
        }

        private void UpdateTransactionsList()
        {
            transactionsListBox.Items.Clear();
            foreach (var transaction in budgetManager.Transactions)
            {
                string type = transaction.Type == TransactionType.Доход ? "+" : "-";
                transactionsListBox.Items.Add($"{transaction.Description} | {type} {transaction.Amount} руб. | {transaction.Date:dd.MM.yyyy}");
            }
        }

        private void UpdateTotalBudget()
        {
            totalBudgetLabel.Text = $"Общий бюджет: {budgetManager.TotalBudget} руб.";
            totalBudgetLabel.ForeColor = budgetManager.TotalBudget >= 0 ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void ClearInputFields()
        {
            descriptionTextBox.Clear();
            amountTextBox.Clear();
            typeComboBox.SelectedIndex = 0;
            datePicker.Value = DateTime.Now;
        }

        private void AddTransactionButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(descriptionTextBox.Text))
            {
                MessageBox.Show("Введите описание!", "Ошибка");
                return;
            }

            if (!decimal.TryParse(amountTextBox.Text, out decimal amount) || amount <= 0)
            {
                MessageBox.Show("Введите положительную сумму!", "Ошибка");
                return;
            }

            TransactionType type = typeComboBox.SelectedIndex == 0 ? TransactionType.Доход : TransactionType.Расход;
            Transaction newTransaction = new Transaction(descriptionTextBox.Text, amount, type, datePicker.Value);

            budgetManager.AddTransaction(newTransaction);
            UpdateTransactionsList();
            UpdateTotalBudget();
            ClearInputFields();
        }

        private void RemoveTransactionButton_Click(object sender, EventArgs e)
        {
            if (transactionsListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите транзакцию для удаления!", "Ошибка");
                return;
            }

            var transaction = budgetManager.Transactions[transactionsListBox.SelectedIndex];
            budgetManager.RemoveTransaction(transaction);
            UpdateTransactionsList();
            UpdateTotalBudget();
        }

        private void UpdateTransactionButton_Click(object sender, EventArgs e)
        {
            if (transactionsListBox.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите транзакцию для обновления!", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(descriptionTextBox.Text))
            {
                MessageBox.Show("Введите описание!", "Ошибка");
                return;
            }

            if (!decimal.TryParse(amountTextBox.Text, out decimal newAmount) || newAmount <= 0)
            {
                MessageBox.Show("Введите положительную сумму!", "Ошибка");
                return;
            }

            TransactionType newType = typeComboBox.SelectedIndex == 0 ? TransactionType.Доход : TransactionType.Расход;
            var transaction = budgetManager.Transactions[transactionsListBox.SelectedIndex];
            budgetManager.UpdateTransaction(transaction, descriptionTextBox.Text, newAmount, newType);

            UpdateTransactionsList();
            UpdateTotalBudget();
            ClearInputFields();
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new BudgetForm());
        }
    }
}