namespace RefactoringLab;

public interface IShippingCarrier
{
    string Name { get; }
    decimal CalculateCost(decimal weightKg);
}

public class AramexCarrier : IShippingCarrier
{
    public string Name => "Aramex";
    public decimal CalculateCost(decimal weightKg) => weightKg * 12m;
}

public class FedExCarrier : IShippingCarrier
{
    public string Name => "FedEx";
    public decimal CalculateCost(decimal weightKg) => weightKg * 15m;
}

public class DhlCarrier : IShippingCarrier
{
    public string Name => "DHL";
    public decimal CalculateCost(decimal weightKg) => weightKg * 18m;
}

public class ShippingCostCalculator
{
    private readonly Dictionary<string, IShippingCarrier> _carriers;

    public ShippingCostCalculator(IEnumerable<IShippingCarrier> carriers)
    {
        _carriers = new Dictionary<string, IShippingCarrier>(StringComparer.OrdinalIgnoreCase);
        foreach (var carrier in carriers)
        {
            _carriers[carrier.Name] = carrier;
        }
    }

    public decimal Calculate(string carrier, decimal weightKg)
    {
        if (!_carriers.TryGetValue(carrier, out var strategy))
            throw new ArgumentException($"Unknown carrier: {carrier}");

        return strategy.CalculateCost(weightKg);
    }
}
