namespace RefactoringLab;

public class BostaCarrier : IShippingCarrier
{
    public string Name => "Bosta";
    public decimal CalculateCost(decimal weightKg) => weightKg * 10m;
}
