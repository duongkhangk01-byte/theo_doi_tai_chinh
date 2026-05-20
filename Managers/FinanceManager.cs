using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Patterns;

namespace PersonalFinanceTracker.Managers
{
    public class FinanceManager
    {
        public List<Wallet> Wallets { get; private set; } = new List<Wallet>();
        public List<Transaction> Transactions { get; private set; } = new List<Transaction>();
        public List<TransferRecord> Transfers { get; private set; } = new List<TransferRecord>();
        public Budget Budget { get; private set; } = new Budget(0);
        public FinancialGoal? Goal { get; private set; }

        private readonly StatisticManager _statisticManager = new StatisticManager();
        private readonly NotificationCenter _notificationCenter = new NotificationCenter();

        public FinanceManager()
        {
            _notificationCenter.Attach(new BudgetObserver());
            _notificationCenter.Attach(new GoalObserver());
        }

        public void AddWallet(Wallet wallet)
        {
            Wallets.Add(wallet);
        }

        public Wallet? FindWalletById(string id)
        {
            return Wallets.FirstOrDefault(w => w.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        public void UpdateWalletBalance(string walletId, decimal newBalance)
        {
            Wallet? wallet = FindWalletById(walletId);
            if (wallet == null) throw new Exception("Không tìm thấy ví.");
            wallet.UpdateBalance(newBalance);
            CheckGoal();
        }

        public void AddTransaction(Transaction transaction)
        {
            Wallet? wallet = FindWalletById(transaction.WalletId);
            if (wallet == null) throw new Exception("Không tìm thấy ví cho giao dịch.");

            transaction.Apply(wallet);
            Transactions.Add(transaction);

            CheckBudget();
            CheckGoal();
        }

        public void TransferMoney(string fromWalletId, string toWalletId, decimal amount, string note)
        {
            if (fromWalletId.Equals(toWalletId, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Không thể chuyển tiền cùng một ví.");

            Wallet? fromWallet = FindWalletById(fromWalletId);
            Wallet? toWallet = FindWalletById(toWalletId);

            if (fromWallet == null || toWallet == null)
                throw new Exception("Không tìm thấy ví nguồn hoặc ví nhận.");

            fromWallet.Withdraw(amount);
            toWallet.Deposit(amount);

            Transfers.Add(new TransferRecord("CT" + DateTime.Now.Ticks, fromWalletId, toWalletId, amount, DateTime.Now, note));
            CheckGoal();
        }

        public void SetBudget(decimal monthlyLimit)
        {
            Budget = new Budget(monthlyLimit);
            CheckBudget();
        }

        public void SetGoal(string name, decimal targetAmount)
        {
            Goal = new FinancialGoal(name, targetAmount);
            CheckGoal();
        }

        public decimal GetTotalIncome()
        {
            return _statisticManager.CalculateTotalIncome(Transactions);
        }

        public decimal GetTotalExpense()
        {
            return _statisticManager.CalculateTotalExpense(Transactions);
        }

        public decimal GetTotalBalance()
        {
            return _statisticManager.CalculateTotalBalance(Wallets);
        }

        public decimal GetCurrentMonthExpense()
        {
            DateTime now = DateTime.Now;
            return _statisticManager.CalculateMonthlyExpense(Transactions, now.Month, now.Year);
        }

        private void CheckBudget()
        {
            decimal monthlyExpense = GetCurrentMonthExpense();
            if (Budget.IsOverBudget(monthlyExpense))
            {
                _notificationCenter.Notify($"Bạn đã vượt ngân sách tháng. Đã chi {monthlyExpense:N0} VND / giới hạn {Budget.MonthlyLimit:N0} VND.");
            }
        }

        private void CheckGoal()
        {
            if (Goal == null) return;

            decimal currentBalance = GetTotalBalance();
            if (Goal.IsAchieved(currentBalance))
            {
                _notificationCenter.Notify($"Bạn đã đạt mục tiêu '{Goal.Name}' với tổng số dư {currentBalance:N0} VND.");
            }
        }

        public FinanceDataDto ToDto()
        {
            var data = new FinanceDataDto();

            foreach (var wallet in Wallets)
            {
                data.Wallets.Add(new WalletDto
                {
                    Type = wallet is BankWallet ? "bank" : "cash",
                    Id = wallet.Id,
                    Name = wallet.Name,
                    Balance = wallet.Balance,
                    BankName = wallet is BankWallet bank ? bank.BankName : ""
                });
            }

            foreach (var transaction in Transactions)
            {
                data.Transactions.Add(new TransactionDto
                {
                    Type = transaction is IncomeTransaction ? "income" : "expense",
                    Id = transaction.Id,
                    WalletId = transaction.WalletId,
                    Amount = transaction.Amount,
                    Category = transaction.Category,
                    Note = transaction.Note,
                    Date = transaction.Date
                });
            }

            foreach (var transfer in Transfers)
            {
                data.Transfers.Add(new TransferDto
                {
                    Id = transfer.Id,
                    FromWalletId = transfer.FromWalletId,
                    ToWalletId = transfer.ToWalletId,
                    Amount = transfer.Amount,
                    Date = transfer.Date,
                    Note = transfer.Note
                });
            }

            data.BudgetLimit = Budget.MonthlyLimit;
            data.GoalName = Goal?.Name ?? "";
            data.GoalTarget = Goal?.TargetAmount ?? 0;

            return data;
        }

        public void LoadFromDto(FinanceDataDto data)
        {
            Wallets.Clear();
            Transactions.Clear();
            Transfers.Clear();

            foreach (var wallet in data.Wallets)
            {
                if (wallet.Type == "bank")
                    Wallets.Add(new BankWallet(wallet.Id, wallet.Name, wallet.Balance, wallet.BankName));
                else
                    Wallets.Add(new CashWallet(wallet.Id, wallet.Name, wallet.Balance));
            }

            foreach (var transaction in data.Transactions)
            {
                if (transaction.Type == "income")
                    Transactions.Add(new IncomeTransaction(transaction.Id, transaction.WalletId, transaction.Amount, transaction.Category, transaction.Note, transaction.Date));
                else
                    Transactions.Add(new ExpenseTransaction(transaction.Id, transaction.WalletId, transaction.Amount, transaction.Category, transaction.Note, transaction.Date));
            }

            foreach (var transfer in data.Transfers)
            {
                Transfers.Add(new TransferRecord(transfer.Id, transfer.FromWalletId, transfer.ToWalletId, transfer.Amount, transfer.Date, transfer.Note));
            }

            Budget = new Budget(data.BudgetLimit);
            Goal = data.GoalTarget > 0 ? new FinancialGoal(data.GoalName, data.GoalTarget) : null;
        }
    }
}
