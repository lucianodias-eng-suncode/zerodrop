namespace ZeroDrop.Core;

public enum BillingCycle { Weekly, Monthly, Quarterly, Yearly }

public sealed record Subscription
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; init; } = "";
    public decimal Price { get; init; }
    public decimal? PreviousPrice { get; init; }
    public BillingCycle Cycle { get; init; } = BillingCycle.Monthly;
    /// <summary>First known charge date. Later charges are counted from it, so month ends do not drift.</summary>
    public DateOnly FirstCharge { get; init; }
    public bool Trial { get; init; }
    public bool InUse { get; init; } = true;
}

public enum AlertKind { TrialEnding, PriceRaised, Unused, DueSoon }

public sealed record Alert(AlertKind Kind, Subscription Item, int Days, decimal YearlyImpact);
