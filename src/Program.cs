using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Linq;
public enum TransactionType
{
Доход,
Расход
}
{
public class Transaction
public string Description { get; set; }
public decimal Amount { get; set; }
public TransactionType Type { get; set; }
public DateTime Date { get; set; }
public Transaction(string description, decimal amount, TransactionType type, DateTime
date)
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
return Transactions.Sum(t => t.Type == TransactionType.Доход ? t.Amount :
-t.Amount);
}
}
{
public BudgetManager()
Transactions = new List<Transaction>();
LoadTransactions();
}
{
public void AddTransaction(Transaction transaction)
if (transaction == null)
{
throw new ArgumentNullException(nameof(transaction));
}
Transactions.Add(transaction);
SaveTransactions();
}
{
public void RemoveTransaction(Transaction transaction)
if (transaction == null)
{
throw new ArgumentNullException(nameof(transaction));
}
Transactions.Remove(transaction);
SaveTransactions();
}
public void UpdateTransaction(Transaction transaction, string newDescription, decimal
newAmount, TransactionType newType)
{
if (transaction == null)
{
throw new ArgumentNullException(nameof(transaction));
}
transaction.Description = newDescription;
transaction.Amount = newAmount;
transaction.Type = newType;
SaveTransactions();
private void SaveTransactions()
File.WriteAllLines("transactions.txt"
, Transactions.Select(t =>
$"{t.Description}|{t.Amount}|{(int)t.Type}|{t.Date.ToString("yyyy-MM-dd HH:mm:ss")}"));
}
{
}
{
private void LoadTransactions()
if (File.Exists("transactions.txt"))
{
var lines = File.ReadAllLines("transactions.txt");
foreach (var line in lines)
{
var parts = line.Split('|');
if (parts.Length == 4)
{
decimal amount;
TransactionType type;
DateTime date;
if (decimal.TryParse(parts[1], out amount) &&
Enum.TryParse(typeof(TransactionType), parts[2], out type) && DateTime.TryParse(parts[3],
out date))
{
Transactions.Add(new Transaction(parts[0], amount, type, date));
}
}
}
}
}
}
{
public class BudgetForm : Form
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
this.Text = "Управление бюджетом";
this.Width = 600;
this.Height = 500;
descriptionTextBox = new TextBox
{
Location = new System.Drawing.Point(10, 10),
Width = 150,
PlaceholderText = "Описание"
};
amountTextBox = new TextBox
{
Location = new System.Drawing.Point(170, 10),
Width = 100,
PlaceholderText = "Сумма"
typeComboBox = new ComboBox
};
{
Location = new System.Drawing.Point(280, 10),
Width = 100,
Items = { "Доход"
,
"Расход" }
};
{
};
{
datePicker = new DateTimePicker
Location = new System.Drawing.Point(390, 10)
addTransactionButton = new Button
Location = new System.Drawing.Point(10, 40),
Text = "Добавить"
,
Width = 100
};
addTransactionButton.Click += AddTransactionButton
_
Click;
removeTransactionButton = new Button
{
Location = new System.Drawing.Point(120, 40),
Text = "Удалить"
,
Width = 100
};
removeTransactionButton.Click += RemoveTransactionButton
_
Click;
updateTransactionButton = new Button
{
Location = new System.Drawing.Point(220, 40),
Text = "Обновить"
,
Width = 120
};
updateTransactionButton.Click += UpdateTransactionButton
_
Click;
transactionsListBox = new ListBox
{
Location = new System.Drawing.Point(10, 70),
Width = 560,
Height = 200
};
{
totalBudgetLabel = new Label
Location = new System.Drawing.Point(10, 280),
Width = 200,
Text = "Общий бюджет: "
};
this.Controls.Add(descriptionTextBox);
this.Controls.Add(amountTextBox);
this.Controls.Add(typeComboBox);
this.Controls.Add(datePicker);
this.Controls.Add(addTransactionButton);
this.Controls.Add(removeTransactionButton);
this.Controls.Add(updateTransactionButton);
this.Controls.Add(transactionsListBox);
this.Controls.Add(totalBudgetLabel);
budgetManager = new BudgetManager();
UpdateTransactionsList();
UpdateTotalBudget();
}
{
private void UpdateTransactionsList()
transactionsListBox.Items.Clear();
foreach (var transaction in budgetManager.Transactions)
{
string type = transaction.Type == TransactionType.Доход ? "Доход" : "Расход";
transactionsListBox.Items.Add($"{transaction.Description} - {type}
({transaction.Amount} руб.)");
}
}
private void UpdateTotalBudget()
totalBudgetLabel.Text = $"Общий бюджет: {budgetManager.TotalBudget} руб.
";
{
}
{
private void AddTransactionButton
_
Click(object sender, EventArgs e)
if (string.IsNullOrEmpty(descriptionTextBox.Text) ||
string.IsNullOrEmpty(amountTextBox.Text))
{
MessageBox.Show("Заполните все поля!");
return;
}
{
decimal amount;
if (!decimal.TryParse(amountTextBox.Text, out amount) || amount < 0)
MessageBox.Show("Неверная сумма!");
return;
TransactionType type = (TransactionType)Enum.Parse(typeof(TransactionType),
typeComboBox.SelectedItem.ToString());
DateTime date = datePicker.Value;
Transaction newTransaction = new Transaction(descriptionTextBox.Text, amount, type,
date);
}
try
{
budgetManager.AddTransaction(newTransaction);
descriptionTextBox.Clear();
amountTextBox.Clear();
UpdateTransactionsList();
UpdateTotalBudget();
}
{
catch (Exception ex)
MessageBox.Show(ex.Message);
}
}
{
private void RemoveTransactionButton
_
Click(object sender, EventArgs e)
if (transactionsListBox.SelectedIndex == -1)
{
MessageBox.Show("Выберите транзакцию для удаления!");
return;
}
string selectedItem = transactionsListBox.SelectedItem.ToString();
string[] parts = selectedItem.Split(new[] { '
-
' }, StringSplitOptions.None);
if (parts.Length >= 2)
{
string description = parts[0].Trim();
string amount = parts[1].Split(' ')[0];
decimal amountValue;
if (decimal.TryParse(amount, out amountValue))
{
var transactionToRemove = budgetManager.Transactions.Find(t => t.Description
== description && t.Amount == amountValue);
if (transactionToRemove != null)
{
try
{
budgetManager.RemoveTransaction(transactionToRemove);
UpdateTransactionsList();
UpdateTotalBudget();
}
{
catch (Exception ex)
MessageBox.Show(ex.Message);
}
}
}
}
}
{
private void UpdateTransactionButton
_
Click(object sender, EventArgs e)
if (transactionsListBox.SelectedIndex == -1)
{
MessageBox.Show("Выберите транзакцию для обновления!");
return;
}
string selectedItem = transactionsListBox.SelectedItem.ToString();
string[] parts = selectedItem.Split(new[] { '
-
' }, StringSplitOptions.None);
if (parts.Length >= 2)
{
string description = parts[0].Trim();
string amount = parts[1].Split(' ')[0];
decimal amountValue;
if (decimal.TryParse(amount, out amountValue))
{
var transactionToUpdate = budgetManager.Transactions.Find(t => t.Description ==
description && t.Amount == amountValue);
if (transactionToUpdate != null)
{
if (string.IsNullOrEmpty(descriptionTextBox.Text) ||
string.IsNullOrEmpty(amountTextBox.Text))
{
MessageBox.Show("Заполните все поля!");
return;
}
{
decimal newAmount;
if (!decimal.TryParse(amountTextBox.Text, out newAmount) || newAmount < 0)
MessageBox.Show("Неверная сумма!");
return;
}
TransactionType newType =
(TransactionType)Enum.Parse(typeof(TransactionType),
typeComboBox.SelectedItem.ToString());
try
{
budgetManager.UpdateTransaction(transactionToUpdate,
descriptionTextBox.Text, newAmount, newType);
UpdateTransactionsList();
UpdateTotalBudget();
}
{
catch (Exception ex)
MessageBox.Show(ex.Message);
}
}
}
}
}
[STAThread]
static void Main()
{
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new BudgetForm());
}
}