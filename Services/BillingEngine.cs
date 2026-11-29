using BuildingFees.Models;

namespace BuildingFees.Services;

/// <summary>
/// Pure calculation logic — no UI dependencies.
/// This is the direct C# equivalent of the Python calculate_bills / round functions.
/// </summary>
public static class BillingEngine
{
    // ── Validation ───────────────────────────────────────────────────────

    public record ValidationResult(bool IsValid, string? ErrorKey, object[]? ErrorArgs = null);

    public static ValidationResult Validate(
        IList<TenantRow> tenants,
        IList<ExpenseRow> expenses)
    {
        double totalExpenses = expenses.Sum(e => e.Amount);
        if (totalExpenses == 0)
            return new(false, "MsgZeroExpenses");

        double totalPerMill = tenants.Sum(t => t.PerMill);
        if (Math.Abs(totalPerMill - 1000) > 0.001)
            return new(false, "MsgPerMillError", [totalPerMill]);

        double totalOpt1 = tenants.Sum(t => t.OptionalPerMill);
        if (Math.Abs(totalOpt1) > 0.001 && Math.Abs(totalOpt1 - 1000) > 0.001)
            return new(false, "MsgOptional1Error", [totalOpt1]);

        double totalOpt2 = tenants.Sum(t => t.OptionalPerMill2);
        if (Math.Abs(totalOpt2) > 0.001 && Math.Abs(totalOpt2 - 1000) > 0.001)
            return new(false, "MsgOptional2Error", [totalOpt2]);

        return new(true, null);
    }

    // ── Calculation ──────────────────────────────────────────────────────

    /// <summary>
    /// Calculates each tenant's bill in-place.
    /// Mirrors the Python calculate_bills() function exactly.
    /// </summary>
    public static void Calculate(IList<TenantRow> tenants, IList<ExpenseRow> expenses)
    {
        int numTenants = tenants.Count;

        foreach (var tenant in tenants)
        {
            double bill = 0;
            foreach (var expense in expenses)
            {
                bill += expense.Method switch
                {
                    SplittingMethod.PerMill         => expense.Amount * tenant.PerMill / 1000.0,
                    SplittingMethod.Equal           => expense.Amount / numTenants,
                    SplittingMethod.OptionalPerMill => expense.Amount * tenant.OptionalPerMill / 1000.0,
                    SplittingMethod.OptionalPerMill2=> expense.Amount * tenant.OptionalPerMill2 / 1000.0,
                    _                               => 0
                };
            }
            // Ceiling to 2 decimal places (matches Python: math.ceil(x * 100) / 100)
            tenant.Bill = Math.Ceiling(bill * 100.0) / 100.0;
        }
    }

    // ── Rounding ─────────────────────────────────────────────────────────

    private const int DecimalLine = 2; // NUM_DECIMAL_LINE from Python

    /// <summary>
    /// Round each bill up to nearest €0.10.
    /// Mirrors Python round_bills_10().
    /// </summary>
    public static void RoundToTen(IList<TenantRow> tenants)
    {
        foreach (var tenant in tenants)
        {
            int decimalPart = (int)(tenant.Bill * 100) % 10;
            if (decimalPart >= DecimalLine)
                tenant.Bill = Math.Round(tenant.Bill + 0.01 * (5 - DecimalLine), 1);
        }
    }

    /// <summary>
    /// Round each bill up to nearest €0.50.
    /// Mirrors Python round_bills_50().
    /// </summary>
    public static void RoundToFifty(IList<TenantRow> tenants)
    {
        foreach (var tenant in tenants)
        {
            int decimalPart = (int)(tenant.Bill * 100) % 100;
            if (decimalPart != 0 && decimalPart != 50)
                tenant.Bill = Math.Ceiling(tenant.Bill * 2.0) / 2.0;
        }
    }
}
