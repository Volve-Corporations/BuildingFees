using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BuildingFees.Models;

/// <summary>
/// Represents one apartment / tenant row.
/// </summary>
public class TenantRow : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private double _perMill;
    private double _optionalPerMill;
    private double _optionalPerMill2;
    private double _bill;

    public int ApartmentNumber { get; set; }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(); }
    }

    public double PerMill
    {
        get => _perMill;
        set { _perMill = value; OnPropertyChanged(); }
    }

    public double OptionalPerMill
    {
        get => _optionalPerMill;
        set { _optionalPerMill = value; OnPropertyChanged(); }
    }

    public double OptionalPerMill2
    {
        get => _optionalPerMill2;
        set { _optionalPerMill2 = value; OnPropertyChanged(); }
    }

    public double Bill
    {
        get => _bill;
        set { _bill = value; OnPropertyChanged(); OnPropertyChanged(nameof(BillDisplay)); }
    }

    /// <summary>Formatted display string shown in the Bill column.</summary>
    public string BillDisplay => Bill == 0 ? "—" : $"{Bill:F2} €";

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>
/// Represents one expense row.
/// </summary>
public class ExpenseRow : INotifyPropertyChanged
{
    private string _expenseName = string.Empty;
    private double _amount;
    private SplittingMethod _method = SplittingMethod.PerMill;

    public string ExpenseName
    {
        get => _expenseName;
        set { _expenseName = value; OnPropertyChanged(); }
    }

    public double Amount
    {
        get => _amount;
        set { _amount = value; OnPropertyChanged(); }
    }

    public SplittingMethod Method
    {
        get => _method;
        set { _method = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

/// <summary>
/// Splitting method options — these are the internal enum values.
/// The UI labels are driven by the active language ResourceDictionary.
/// </summary>
public enum SplittingMethod
{
    PerMill,
    Equal,
    OptionalPerMill,
    OptionalPerMill2
}
