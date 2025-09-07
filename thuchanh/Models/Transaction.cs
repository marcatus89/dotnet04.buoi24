// Transaction.cs
using System;
using System.Collections.Generic;
public class Transaction
{
    public string Type { get; set; } // "Deposit" hoặc "Withdraw"
    public double Amount { get; set; }
    public DateTime Date { get; set; }
}

// MyWalletData.cs
public class MyWalletData
{
    public double Balance { get; set; } = 2499.73; // Khởi tạo số dư ban đầu
    public List<Transaction> History { get; set; } = new List<Transaction>();
}