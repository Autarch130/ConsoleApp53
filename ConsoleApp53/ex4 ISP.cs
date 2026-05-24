public interface IPrinter
{
    void Print();
}

public interface IScanner
{
    void Scan();
}

public interface IFax
{
    void Fax();
}

public class BasicPrinter : IPrinter
{
    public void Print() => Console.WriteLine("Печать документа...");
}

public class MultiFunctionPrinter : IPrinter, IScanner, IFax
{
    public void Print() => Console.WriteLine("Печать...");
    public void Scan() => Console.WriteLine("Сканирование...");
    public void Fax() => Console.WriteLine("Отправка факса...");
}