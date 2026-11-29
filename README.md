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

## Publishing the source on GitHub

Before publishing, check that no real tenant information or other private
details are in files you plan to upload. The local `tenant_data.txt` is ignored;
the example file is safe to share.

To publish this desktop project:

1. Create a repository on GitHub. If you want the source to be public, choose
   **Public**. Leave the options to add a README, `.gitignore`, or license
   unchecked because this project already has files for those.
2. Open PowerShell in this project folder and run the commands below. Replace
   `YOUR-USERNAME` with your GitHub username and `BuildingFees` if you chose a
   different repository name.

```powershell
cd "C:\Users\sihon\Documents\BuildingFees\BuildingFees"
git init
git add .
git status --short
```

Check the `git status` output before continuing: `tenant_data.txt` should not
appear, while `tenant_data.example.txt` should. Then run:

```powershell
git commit -m "Initial commit"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/BuildingFees.git
git push -u origin main
```

GitHub will ask you to sign in or authorize the push if needed.

> **Note:** Uploading this project to GitHub does not make the current WPF
> desktop app run as a website. GitHub Pages only hosts static websites, so a
> web version will need to be created separately before visitors can use it
> in a browser.

---

## Output Files

Exports are saved to: `~/Desktop/Building fees/`

- `building_fees_report_<Month>_<Year>.pdf`
- `building_fees_report_<Month>_<Year>.xlsx`
