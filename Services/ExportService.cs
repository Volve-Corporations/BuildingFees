using BuildingFees.Models;
using ClosedXML.Excel;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System.IO;

namespace BuildingFees.Services;

/// <summary>
/// Generates PDF and Excel exports.
/// PDF uses PdfSharp; Excel uses ClosedXML.
/// Both files are saved to ~/Desktop/Building fees/
/// </summary>
public static class ExportService
{
    private static readonly string OutputFolder =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Building fees");

    // ── Public entry point ───────────────────────────────────────────────

    /// <summary>Exports both PDF and Excel and returns the PDF file path.</summary>
    public static string Export(
        string month, string year, string note,
        IList<TenantRow> tenants,
        IList<ExpenseRow> expenses)
    {
        Directory.CreateDirectory(OutputFolder);

        string stamp       = $"{month}_{year}";
        string pdfPath     = Path.Combine(OutputFolder, $"building_fees_report_{stamp}.pdf");
        string excelPath   = Path.Combine(OutputFolder, $"building_fees_report_{stamp}.xlsx");

        ExportPdf(pdfPath, month, year, note, tenants);
        ExportExcel(excelPath, month, year, note, tenants, expenses);

        return pdfPath;
    }

    // ── PDF ──────────────────────────────────────────────────────────────

    private static void ExportPdf(
        string path, string month, string year, string note,
        IList<TenantRow> tenants)
    {
        using var document = new PdfDocument();
        document.Info.Title = $"Building Fees {month} {year}";

        var page = document.AddPage();
        page.Size = PdfSharp.PageSize.A4;

        using var gfx = XGraphics.FromPdfPage(page);

        double w = page.Width.Point;
        double y = 60; // start near top, going down

        // Fonts
        var fontTitle   = new XFont("Arial", 18, XFontStyleEx.Bold);
        var fontHeader  = new XFont("Arial", 11, XFontStyleEx.Bold);
        var fontBody    = new XFont("Arial", 11, XFontStyleEx.Regular);
        var fontNote    = new XFont("Arial",  9, XFontStyleEx.Italic);

        // ── Title ──
        string title = $"Building Fees Report — {month} {year}";
        double titleW = gfx.MeasureString(title, fontTitle).Width;
        gfx.DrawString(title, fontTitle, XBrushes.DarkBlue, (w - titleW) / 2, y);
        y += 30;

        // ── Divider ──
        gfx.DrawLine(new XPen(XColor.FromArgb(200, 200, 210), 0.5), 60, y, w - 60, y);
        y += 20;

        // ── Column headers ──
        gfx.DrawString("Apartment",   fontHeader, XBrushes.Black,  60, y);
        gfx.DrawString("Tenant Name", fontHeader, XBrushes.Black, 130, y);
        gfx.DrawString("Per Mill",    fontHeader, XBrushes.Black, 330, y);
        gfx.DrawString("Bill (€)",    fontHeader, XBrushes.Black, 440, y);
        y += 18;

        gfx.DrawLine(new XPen(XColor.FromArgb(180, 180, 190), 0.5), 60, y, w - 60, y);
        y += 14;

        // ── Tenant rows ──
        foreach (var t in tenants)
        {
            gfx.DrawString($"Apt. {t.ApartmentNumber}", fontBody, XBrushes.Black,  60, y);
            gfx.DrawString(t.Name,                      fontBody, XBrushes.Black, 130, y);
            gfx.DrawString($"{t.PerMill}",              fontBody, XBrushes.Black, 330, y);
            gfx.DrawString($"€{t.Bill:F2}",             fontBody, XBrushes.Black, 440, y);
            y += 18;
        }

        y += 10;
        gfx.DrawLine(new XPen(XColor.FromArgb(180, 180, 190), 0.5), 60, y, w - 60, y);
        y += 18;

        // ── Totals ──
        double totalBill = tenants.Sum(t => t.Bill);
        gfx.DrawString($"Total Bill:", fontHeader, XBrushes.Black,    330, y);
        gfx.DrawString($"€{totalBill:F2}", fontBody, XBrushes.Black,  440, y);
        y += 30;

        // ── Note ──
        if (!string.IsNullOrWhiteSpace(note))
        {
            gfx.DrawString($"Note: {note}", fontNote, XBrushes.Black, 60, y);
        }

        document.Save(path);
    }

    // ── Excel ────────────────────────────────────────────────────────────

    private static void ExportExcel(
        string path, string month, string year, string note,
        IList<TenantRow> tenants,
        IList<ExpenseRow> expenses)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Building Fees");

        // ── Header ──
        ws.Cell("A1").Value = $"Building Fees Report — {month} {year}";
        ws.Cell("A1").Style.Font.Bold      = true;
        ws.Cell("A1").Style.Font.FontSize  = 14;
        ws.Range("A1:F1").Merge();

        // ── Tenant table header ──
        int row = 3;
        string[] tenantHeaders = ["Apt #", "Tenant Name", "Per Mill", "Opt. Per Mill", "Opt. Per Mill 2", "Bill (€)"];
        for (int c = 0; c < tenantHeaders.Length; c++)
        {
            var cell = ws.Cell(row, c + 1);
            cell.Value                     = tenantHeaders[c];
            cell.Style.Font.Bold           = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#EFF6FF");
        }
        row++;

        // ── Tenant data ──
        foreach (var t in tenants)
        {
            ws.Cell(row, 1).Value = t.ApartmentNumber;
            ws.Cell(row, 2).Value = t.Name;
            ws.Cell(row, 3).Value = t.PerMill;
            ws.Cell(row, 4).Value = t.OptionalPerMill;
            ws.Cell(row, 5).Value = t.OptionalPerMill2;
            ws.Cell(row, 6).Value = Math.Round(t.Bill, 2);
            ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
            row++;
        }

        // ── Total row ──
        row++;
        ws.Cell(row, 5).Value          = "Total Bill:";
        ws.Cell(row, 5).Style.Font.Bold = true;
        ws.Cell(row, 6).Value          = Math.Round(tenants.Sum(t => t.Bill), 2);
        ws.Cell(row, 6).Style.Font.Bold = true;
        ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";

        // ── Expenses section ──
        row += 2;
        string[] expHeaders = ["Expense Name", "Amount (€)", "Splitting Method"];
        for (int c = 0; c < expHeaders.Length; c++)
        {
            var cell = ws.Cell(row, c + 1);
            cell.Value                     = expHeaders[c];
            cell.Style.Font.Bold           = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F0FDF4");
        }
        row++;

        foreach (var e in expenses)
        {
            ws.Cell(row, 1).Value = e.ExpenseName;
            ws.Cell(row, 2).Value = Math.Round(e.Amount, 2);
            ws.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 3).Value = e.Method.ToString();
            row++;
        }

        // ── Note ──
        row += 2;
        ws.Cell(row, 1).Value            = $"Note: {note}";
        ws.Cell(row, 1).Style.Font.Italic = true;

        ws.Columns().AdjustToContents();
        wb.SaveAs(path);
    }
}
