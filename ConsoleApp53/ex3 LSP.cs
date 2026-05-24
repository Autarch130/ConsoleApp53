public abstract class Bird
{
    public abstract void MakeSound();
}

public interface IFlyable
{
    void Fly();
}

public class Eagle : Bird, IFlyable
{
    public override void MakeSound() => Console.WriteLine("Орел кричит");
    public void Fly() => Console.WriteLine("Орел летит");
}

public class Ostrich : Bird
{
    public override void MakeSound() => Console.WriteLine("Страус издает звуки");
}