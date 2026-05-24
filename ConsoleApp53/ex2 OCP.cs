public interface IDiscountStrategy
{
    double CalculateDiscount(double amount);
}

public class RegularDiscount : IDiscountStrategy
{
    public double CalculateDiscount(double amount) => amount * 0.05;
}

public class VipDiscount : IDiscountStrategy
{
    public double CalculateDiscount(double amount) => amount * 0.15;
}

public class DiscountCalculator
{
    public double CalculateDiscount(IDiscountStrategy strategy, double amount)
    {
        return strategy.CalculateDiscount(amount);
    }
}