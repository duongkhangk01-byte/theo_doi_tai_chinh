using System.Text;
using PersonalFinanceTracker.Managers;
using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Patterns;

namespace PersonalFinanceTracker
{
    internal class Program
    {
        private static readonly FinanceManager financeManager = new FinanceManager();
        private const string DataFile = "finance_data.json";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int choice;
            do
            {
                ShowMenu();
                choice = InputHelper.ReadInt("Chọn chức năng: ", 0, 12);
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1: AddWallet(); break;
                        case 2: ShowWallets(); break;
                        case 3: UpdateWalletBalance(); break;
                        case 4: AddTransaction("income"); break;
                        case 5: AddTransaction("expense"); break;
                        case 6: ShowTransactions(); break;
                        case 7: TransferMoney(); break;
                        case 8: SetBudget(); break;
                        case 9: SetGoal(); break;
                        case 10: ShowStatistics(); break;
                        case 11: SaveData(); break;
                        case 12: LoadData(); break;
                        case 0: Console.WriteLine("Thoát chương trình."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Lỗi: " + ex.Message);
                    Console.ResetColor();
                }

                if (choice != 0)
                {
                    Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                }
            } while (choice != 0);
        }

        private static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("===== THEO DÕI TÀI CHÍNH CÁ NHÂN =====");
            Console.WriteLine("1. Thêm ví tiền");
            Console.WriteLine("2. Xem danh sách ví");
            Console.WriteLine("3. Cập nhật số dư ví");
            Console.WriteLine("4. Thêm giao dịch thu nhập");
            Console.WriteLine("5. Thêm giao dịch chi tiêu");
            Console.WriteLine("6. Xem danh sách giao dịch");
            Console.WriteLine("7. Chuyển tiền giữa các ví");
            Console.WriteLine("8. Đặt ngân sách chi tiêu tháng");
            Console.WriteLine("9. Đặt mục tiêu tài chính");
            Console.WriteLine("10. Xem thống kê");
            Console.WriteLine("11. Lưu dữ liệu ra file");
            Console.WriteLine("12. Đọc dữ liệu từ file");
            Console.WriteLine("0. Thoát");
            Console.WriteLine("======================================");
        }

        private static void AddWallet()
        {
            Console.WriteLine("--- THÊM VÍ TIỀN ---");
            int type = InputHelper.ReadInt("Loại ví (1. Tiền mặt, 2. Ngân hàng): ", 1, 2);
            string name = InputHelper.ReadString("Tên ví: ");
            decimal balance = InputHelper.ReadDecimal("Số dư ban đầu: ", 0);
            string id = "VI" + DateTime.Now.Ticks;

            if (type == 1)
            {
                financeManager.AddWallet(new CashWallet(id, name, balance));
            }
            else
            {
                string bankName = InputHelper.ReadString("Tên ngân hàng: ");
                financeManager.AddWallet(new BankWallet(id, name, balance, bankName));
            }

            Console.WriteLine("Thêm ví thành công.");
        }

        private static void ShowWallets()
        {
            Console.WriteLine("--- DANH SÁCH VÍ ---");
            if (financeManager.Wallets.Count == 0)
            {
                Console.WriteLine("Chưa có ví nào.");
                return;
            }

            foreach (var wallet in financeManager.Wallets)
                Console.WriteLine(wallet.GetInfo());
        }

        private static void UpdateWalletBalance()
        {
            ShowWallets();
            string id = InputHelper.ReadString("Nhập mã ví cần cập nhật: ");
            decimal balance = InputHelper.ReadDecimal("Nhập số dư mới: ", 0);
            financeManager.UpdateWalletBalance(id, balance);
            Console.WriteLine("Cập nhật số dư thành công.");
        }

        private static void AddTransaction(string type)
        {
            Console.WriteLine(type == "income" ? "--- THÊM THU NHẬP ---" : "--- THÊM CHI TIÊU ---");
            ShowWallets();

            string walletId = InputHelper.ReadString("Nhập mã ví: ");
            decimal amount = InputHelper.ReadDecimal("Nhập số tiền: ", 1);
            string category = InputHelper.ReadString("Nhập danh mục: ");
            Console.Write("Ghi chú: ");
            string note = Console.ReadLine() ?? "";

            var transaction = TransactionFactory.CreateTransaction(type, walletId, amount, category, note);
            financeManager.AddTransaction(transaction);

            Console.WriteLine("Thêm giao dịch thành công.");
        }

        private static void ShowTransactions()
        {
            Console.WriteLine("--- DANH SÁCH GIAO DỊCH ---");
            if (financeManager.Transactions.Count == 0)
            {
                Console.WriteLine("Chưa có giao dịch nào.");
                return;
            }

            foreach (var transaction in financeManager.Transactions)
                Console.WriteLine(transaction.GetInfo());

            if (financeManager.Transfers.Count > 0)
            {
                Console.WriteLine("--- LỊCH SỬ CHUYỂN TIỀN ---");
                foreach (var transfer in financeManager.Transfers)
                    Console.WriteLine(transfer.GetInfo());
            }
        }

        private static void TransferMoney()
        {
            Console.WriteLine("--- CHUYỂN TIỀN GIỮA CÁC VÍ ---");
            ShowWallets();
            string fromWalletId = InputHelper.ReadString("Mã ví nguồn: ");
            string toWalletId = InputHelper.ReadString("Mã ví nhận: ");
            decimal amount = InputHelper.ReadDecimal("Số tiền chuyển: ", 1);
            Console.Write("Ghi chú: ");
            string note = Console.ReadLine() ?? "";

            financeManager.TransferMoney(fromWalletId, toWalletId, amount, note);
            Console.WriteLine("Chuyển tiền thành công.");
        }

        private static void SetBudget()
        {
            decimal limit = InputHelper.ReadDecimal("Nhập ngân sách chi tiêu tháng: ", 0);
            financeManager.SetBudget(limit);
            Console.WriteLine("Đặt ngân sách thành công.");
        }

        private static void SetGoal()
        {
            string name = InputHelper.ReadString("Tên mục tiêu: ");
            decimal target = InputHelper.ReadDecimal("Số tiền mục tiêu: ", 1);
            financeManager.SetGoal(name, target);
            Console.WriteLine("Đặt mục tiêu thành công.");
        }

        private static void ShowStatistics()
        {
            Console.WriteLine("--- THỐNG KÊ TÀI CHÍNH ---");
            Console.WriteLine($"Tổng thu: {financeManager.GetTotalIncome():N0} VND");
            Console.WriteLine($"Tổng chi: {financeManager.GetTotalExpense():N0} VND");
            Console.WriteLine($"Chi trong tháng hiện tại: {financeManager.GetCurrentMonthExpense():N0} VND");
            Console.WriteLine($"Tổng số dư các ví: {financeManager.GetTotalBalance():N0} VND");
            Console.WriteLine($"Ngân sách tháng: {financeManager.Budget.MonthlyLimit:N0} VND");

            if (financeManager.Goal != null)
            {
                decimal progress = financeManager.Goal.GetProgressPercent(financeManager.GetTotalBalance());
                Console.WriteLine($"Mục tiêu: {financeManager.Goal.Name} - {financeManager.Goal.TargetAmount:N0} VND - Tiến độ: {progress:N1}%");
            }
        }

        private static void SaveData()
        {
            FileManager.Instance.SaveData(DataFile, financeManager.ToDto());
            Console.WriteLine($"Đã lưu dữ liệu vào file {DataFile}.");
        }

        private static void LoadData()
        {
            FinanceDataDto? data = FileManager.Instance.LoadData(DataFile);
            if (data == null)
            {
                Console.WriteLine("Chưa có file dữ liệu để đọc.");
                return;
            }

            financeManager.LoadFromDto(data);
            Console.WriteLine("Đọc dữ liệu thành công.");
        }
    }
}
