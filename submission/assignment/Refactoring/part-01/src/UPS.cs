namespace RefactoringLab;

public class UPS : ICarrier
{
    public decimal Cost(decimal weightKg) => weightKg * 16m;
}
