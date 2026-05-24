public class Invoice
{
    public int Id { get; set; }
    public List<string> Items { get; set; } = new List<string>();
    public double TotalAmount { get; set; }
}

public class InvoiceCalculator
{
    public void CalculateTotal(Invoice invoice)
    {
        invoice.TotalAmount = invoice.Items.Count * 150.0;
    }
}

public class InvoiceRepository
{
    public void SaveToDatabase(Invoice invoice)
    {
        Console.WriteLine($"Сохранение инвойса {invoice.Id} в базу данных...");
    }
}

public class InvoiceNotifier
{
    public void SendEmailNotification(Invoice invoice)
    {
        Console.WriteLine($"Отправка инвойса {invoice.Id} на email пользователя...");
    }
}