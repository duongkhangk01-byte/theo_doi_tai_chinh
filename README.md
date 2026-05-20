# Theo dõi tài chính cá nhân

Project môn Lập trình hướng đối tượng - Console App C#.

## Chức năng chính
- Quản lý ví tiền: thêm ví, xem ví, cập nhật số dư.
- Quản lý giao dịch: thêm thu nhập, thêm chi tiêu, xem giao dịch.
- Chuyển tiền giữa các ví.
- Đặt ngân sách chi tiêu và cảnh báo vượt ngân sách.
- Đặt mục tiêu tài chính và cảnh báo khi đạt mục tiêu.
- Thống kê tổng thu, tổng chi, tổng số dư.
- Lưu và đọc dữ liệu từ file JSON.

## Kiến thức OOP áp dụng
- Class, object, constructor, đóng gói.
- Kế thừa: `Wallet`, `CashWallet`, `BankWallet`; `Transaction`, `IncomeTransaction`, `ExpenseTransaction`.
- Đa hình: gọi `Apply()` và `GetTransactionType()` theo đối tượng thực tế.
- Singleton: `FileManager`.
- Factory: `TransactionFactory`.
- Observer: `NotificationCenter`, `BudgetObserver`, `GoalObserver`.

## Cách chạy
1. Mở Visual Studio.
2. Chọn **Open a project or solution**.
3. Mở file `PersonalFinanceTracker.csproj`.
4. Nhấn **F5** hoặc **Ctrl + F5** để chạy.

Hoặc chạy bằng terminal:

```bash
dotnet run
```

## File dữ liệu
Chương trình lưu dữ liệu vào file `finance_data.json` trong thư mục chạy chương trình.
