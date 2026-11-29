# Building Fees Calculator — C# / WPF (.NET 8)

A modern rewrite of the Python/tkinter building expenses calculator.

---

## Requirements

- **Windows 10 / 11**
- [**.NET 8 SDK**](https://dotnet.microsoft.com/download/dotnet/8.0) (free)
- [**Visual Studio 2022**](https://visualstudio.microsoft.com/) (Community is free)
  — or any editor + `dotnet` CLI

---

## Building & Running

### With Visual Studio
1. Open `BuildingFees.csproj`
2. Press **F5** (or Run)

### With the .NET CLI
```bash
cd BuildingFees
dotnet run
```

NuGet packages restore automatically on first build:
- `PdfSharp` — PDF generation
- `ClosedXML` — Excel generation

---

## Project Structure

```
BuildingFees/
├── App.xaml / App.xaml.cs          ← Application entry point; merges resources
├── BuildingFees.csproj             ← Project & NuGet references
├── docs/                           ← Static website for GitHub Pages
├── .github/workflows/pages.yml     ← Publishes docs/ to GitHub Pages
│
├── Models/
│   └── Models.cs                   ← TenantRow, ExpenseRow, SplittingMethod enum
│
├── ViewModels/
│   └── MainViewModel.cs            ← All business logic (MVVM), commands
│
├── Views/
│   ├── MainWindow.xaml             ← UI layout (XAML only — no logic here)
│   ├── MainWindow.xaml.cs          ← Thin code-behind (language switch only)
│   └── Converters.cs               ← MessageKind → Brush/FontWeight
│
├── Services/
│   ├── BillingEngine.cs            ← Pure calculation & rounding logic
│   ├── ExportService.cs            ← PDF + Excel export
│   └── Loc.cs                      ← Runtime language/string resolver
│
└── Resources/
    ├── Theme.xaml                  ← Colours, fonts, control styles
    ├── Strings.en.xaml             ← English UI strings
    └── Strings.gr.xaml             ← Greek UI strings
```

---

## Customisation Guide

### Change the colour scheme
Open **`Resources/Theme.xaml`** and edit the 5 colour values at the top:
```xml
<Color x:Key="AccentColor">#2563EB</Color>      ← Primary blue
<Color x:Key="HeaderBgColor">#1E3A8A</Color>    ← Header bar
<Color x:Key="SuccessColor">#16A34A</Color>     ← Success messages
...
```
Everything else derives from these automatically.

### Change the font
In `Resources/Theme.xaml`:
```xml
<FontFamily x:Key="AppFont">Segoe UI</FontFamily>
```
Replace `Segoe UI` with any font installed on the machine.

### Change the default language
In **`App.xaml`**, change:
```xml
<ResourceDictionary Source="Resources/Strings.en.xaml"/>
```
to:
```xml
<ResourceDictionary Source="Resources/Strings.gr.xaml"/>
```
Users can also switch at runtime with the **EN / ΕΛ** buttons in the header.

### Add or edit UI strings
Edit **`Resources/Strings.en.xaml`** or **`Resources/Strings.gr.xaml`** directly.
No C# code changes needed.

### Change the number of tenants or expenses
In **`ViewModels/MainViewModel.cs`**:
```csharp
public const int NumTenants  = 12;   // ← change here
public const int NumExpenses = 6;    // ← change here
```

---

## Tenant Data File

The app loads tenant names and per-mill values from `tenant_data.txt`
(same format as the Python version):

```
Apartment 1/100
Apartment 2/100
...
```

The repository includes `tenant_data.example.txt` with fictional sample data.
To set up a local copy, copy it to `tenant_data.txt` next to the `.exe`
(or in the working directory when running from CLI), then edit it with your
tenant information. `tenant_data.txt` is excluded from Git so local names and
values are not uploaded accidentally.

## Updating this GitHub repository

Before publishing, check that no real tenant information or other private
details are in files you plan to upload. The local `tenant_data.txt` is ignored;
the example file is safe to share.

This project is already connected to
`https://github.com/gduation14-lgtm/BuildingFees`. After making changes, open
PowerShell in the project folder and check which files will be uploaded:

```powershell
cd "C:\Users\sihon\Documents\BuildingFees\BuildingFees"
git add .
git status --short
```

Make sure no private data is listed and `tenant_data.txt` does not appear.
Then save and upload the changes:

```powershell
git commit -m "Describe your changes"
git push
```

## Browser version and GitHub Pages

The `docs/` folder contains a browser-based version of the calculator. It
calculates bills in the browser and lets users download PDF and Excel reports.
Tenant and expense entries are not uploaded to a server or saved by the site.
The export buttons use libraries loaded from public CDNs, so an internet
connection is needed to create the files.

To publish the website:

1. In the GitHub repository, open **Settings → Pages** and set **Build and
   deployment → Source** to **GitHub Actions**.
2. Push the `docs/` folder and `.github/workflows/pages.yml` to the `main`
   branch.
3. Open the **Actions** tab and wait for the Pages deployment workflow to
   finish successfully.

The website will be available at
`https://gduation14-lgtm.github.io/BuildingFees/`. Later pushes to `main`
automatically publish website changes.

---

## Output Files

Exports are saved to: `~/Desktop/Building fees/`

- `building_fees_report_<Month>_<Year>.pdf`
- `building_fees_report_<Month>_<Year>.xlsx`
