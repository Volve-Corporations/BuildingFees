using BuildingFees.Models;
using BuildingFees.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace BuildingFees.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    // ── Constants (change here to add/remove tenants or expenses) ────────
    public const int NumTenants  = 12;
    public const int NumExpenses = 6;

    // ── Collections ──────────────────────────────────────────────────────
    public ObservableCollection<TenantRow>  Tenants  { get; } = [];
    public ObservableCollection<ExpenseRow> Expenses { get; } = [];

    // ── Available splitting methods for ComboBox ─────────────────────────
    public IReadOnlyList<SplittingMethodItem> SplittingMethods { get; }

    // ── Header fields ────────────────────────────────────────────────────
    private string _month = DateTime.Now.ToString("MMMM");
    public string Month
    {
        get => _month;
        set { _month = value; OnPropertyChanged(); }
    }

    private string _year = DateTime.Now.Year.ToString();
    public string Year
    {
        get => _year;
        set { _year = value; OnPropertyChanged(); }
    }

    private string _note = string.Empty;
    public string Note
    {
        get => _note;
        set { _note = value; OnPropertyChanged(); }
    }

    // ── Status ───────────────────────────────────────────────────────────
    private string _statusMessage = string.Empty;
    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    private MessageKind _statusKind = MessageKind.Info;
    public MessageKind StatusKind
    {
        get => _statusKind;
        set { _statusKind = value; OnPropertyChanged(); }
    }

    // ── Totals ───────────────────────────────────────────────────────────
    private double _totalExpenses;
    public double TotalExpenses
    {
        get => _totalExpenses;
        set { _totalExpenses = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalExpensesDisplay)); }
    }
    public string TotalExpensesDisplay => $"{TotalExpenses:F2} €";

    private double _totalBill;
    public double TotalBill
    {
        get => _totalBill;
        set { _totalBill = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalBillDisplay)); }
    }
    public string TotalBillDisplay => $"{TotalBill:F2} €";

    // ── State flag ───────────────────────────────────────────────────────
    private bool _readyToExport;
    public bool ReadyToExport
    {
        get => _readyToExport;
        set { _readyToExport = value; OnPropertyChanged(); }
    }

    // ── Commands ─────────────────────────────────────────────────────────
    public ICommand CalculateCommand  { get; }
    public ICommand RoundToTenCommand { get; }
    public ICommand RoundToFiftyCommand { get; }
    public ICommand ExportCommand     { get; }

    // ── Constructor ──────────────────────────────────────────────────────
    public MainViewModel()
    {
        // Populate splitting methods list (display names come from Loc at runtime)
        SplittingMethods =
        [
            new(SplittingMethod.PerMill,          "SplitPerMill"),
            new(SplittingMethod.Equal,             "SplitEqual"),
            new(SplittingMethod.OptionalPerMill,   "SplitOptional1"),
            new(SplittingMethod.OptionalPerMill2,  "SplitOptional2"),
        ];

        // Initialise tenant rows
        for (int i = 0; i < NumTenants; i++)
            Tenants.Add(new TenantRow { ApartmentNumber = i + 1 });

        // Initialise expense rows
        for (int i = 0; i < NumExpenses; i++)
            Expenses.Add(new ExpenseRow());

        // Wire commands
        CalculateCommand    = new RelayCommand(_ => Calculate());
        RoundToTenCommand   = new RelayCommand(_ => RoundToTen(),   _ => ReadyToExport);
        RoundToFiftyCommand = new RelayCommand(_ => RoundToFifty(), _ => ReadyToExport);
        ExportCommand       = new RelayCommand(_ => Export(),       _ => ReadyToExport);

        // Attempt to load saved tenant data
        LoadTenantData();

        SetStatus("MsgReady", MessageKind.Info);
    }

    // ── Actions ──────────────────────────────────────────────────────────

    private void Calculate()
    {
        ReadyToExport = false;
        try
        {
            var validation = BillingEngine.Validate(Tenants, Expenses);
            if (!validation.IsValid)
            {
                SetStatus(validation.ErrorKey!, MessageKind.Error, validation.ErrorArgs);
                return;
            }

            BillingEngine.Calculate(Tenants, Expenses);
            TotalExpenses = Expenses.Sum(e => e.Amount);
            TotalBill     = Tenants.Sum(t => t.Bill);
            ReadyToExport = true;
            SetStatus("MsgCalcDone", MessageKind.Success);
        }
        catch (FormatException)
        {
            SetStatus("MsgInvalidInput", MessageKind.Error);
        }
    }

    private void RoundToTen()
    {
        try
        {
            BillingEngine.RoundToTen(Tenants);
            TotalBill = Tenants.Sum(t => t.Bill);
        }
        catch
        {
            SetStatus("MsgRoundError", MessageKind.Error);
        }
    }

    private void RoundToFifty()
    {
        try
        {
            BillingEngine.RoundToFifty(Tenants);
            TotalBill = Tenants.Sum(t => t.Bill);
        }
        catch
        {
            SetStatus("MsgRoundError", MessageKind.Error);
        }
    }

    private void Export()
    {
        try
        {
            string path = ExportService.Export(Month, Year, Note, Tenants, Expenses);
            SetStatus("MsgExported", MessageKind.Success, [path]);
        }
        catch
        {
            SetStatus("MsgExportError", MessageKind.Error);
        }
    }

    // ── Tenant data persistence ──────────────────────────────────────────

    private const string TenantDataFile = "tenant_data.txt";

    /// <summary>
    /// Reads tenant_data.txt in the same format as the Python version:
    /// each line → TenantName/PerMill
    /// </summary>
    private void LoadTenantData()
    {
        if (!File.Exists(TenantDataFile)) return;
        try
        {
            var lines = File.ReadAllLines(TenantDataFile, System.Text.Encoding.UTF8);
            for (int i = 0; i < Math.Min(lines.Length, NumTenants); i++)
            {
                var parts = lines[i].Trim().Split('/');
                if (parts.Length >= 2 && double.TryParse(parts[1], out double pm))
                {
                    Tenants[i].Name    = parts[0];
                    Tenants[i].PerMill = pm;
                }
            }
        }
        catch { /* silently ignore — file may be corrupt */ }
    }

    // ── Helpers ──────────────────────────────────────────────────────────

    private void SetStatus(string key, MessageKind kind, object[]? args = null)
    {
        StatusMessage = args != null ? Loc.GetF(key, args) : Loc.Get(key);
        StatusKind    = kind;
    }

    // ── INotifyPropertyChanged ───────────────────────────────────────────
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

// ── Supporting types ─────────────────────────────────────────────────────────

public enum MessageKind { Info, Success, Error }

/// <summary>Wraps a SplittingMethod enum value with a display label for binding.</summary>
public record SplittingMethodItem(SplittingMethod Value, string LabelKey)
{
    public string DisplayName => Loc.Get(LabelKey);
}

/// <summary>Generic ICommand implementation.</summary>
public class RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null) : ICommand
{
    public bool CanExecute(object? p) => canExecute?.Invoke(p) ?? true;
    public void Execute(object? p)    => execute(p);
    public event EventHandler? CanExecuteChanged
    {
        add    => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
