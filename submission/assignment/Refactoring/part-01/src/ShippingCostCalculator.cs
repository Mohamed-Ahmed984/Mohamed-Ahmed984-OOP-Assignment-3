namespace RefactoringLab;

public interface ICarrier
{
    decimal Cost(decimal weightKg);
}

public class Aramex : ICarrier
{
    public decimal Cost(decimal weightKg) => weightKg * 12m;
}

public class FedEx : ICarrier
{
    public decimal Cost(decimal weightKg) => weightKg * 15m;
}

public class DHL : ICarrier
{
    public decimal Cost(decimal weightKg) => weightKg * 18m;
}

public class ShippingCostCalculator
{
    public decimal Calculate(ICarrier carrier, decimal weightKg) => carrier.Cost(weightKg);
}
