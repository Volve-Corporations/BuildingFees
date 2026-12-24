(() => {
  "use strict";

  const tenantWeights = [100, 100, 100, 100, 100, 100, 100, 100, 50, 50, 50, 50];
  const tenantCount = 12;
  const expenseCount = 6;

  const strings = {
    en: {
      homePage: "Home page",
      appTitle: "Building Fees Calculator",
      labelMonth: "Month",
      labelYear: "Year",
      labelNote: "Note",
      sectionTenants: "Tenants",
      sectionExpenses: "Expenses",
      colApartment: "Apt.",
      colName: "Name",
      colPerMill: "Per Mill",
      colOptional1: "Opt. Per Mill",
      colOptional2: "Opt. Per Mill 2",
      colBill: "Bill (€)",
      colExpenseName: "Name",
      colAmount: "Amount (€)",
      colSplitting: "Splitting Method",
      labelTotalExpenses: "Total Expenses:",
      labelTotalBill: "Total Bill:",
      splitPerMill: "Per Mill",
      splitEqual: "Equal",
      splitOptional1: "Optional Per Mill",
      splitOptional2: "Optional Per Mill 2",
      btnCalculate: "Calculate Bills",
      btnRound10: "Round to €0.10",
      btnRound50: "Round to €0.50",
      btnPdf: "Download PDF",
      btnExcel: "Download Excel",
      privacyNote: "Your entries stay in this browser and are not uploaded or saved.",
      msgReady: "Ready. Enter data and click Calculate.",
      msgChanged: "Inputs changed. Calculate again before downloading.",
      msgZeroExpenses: "Total expenses cannot be zero.",
      msgPerMillError: "Per mill values must add up to 1000. Current total: {0}",
      msgOptional1Error: "Optional per mill must be 0 or 1000. Current total: {0}",
      msgOptional2Error: "Optional per mill 2 must be 0 or 1000. Current total: {0}",
      msgInvalidInput: "Please enter valid numbers in all amount and per-mill fields.",
      msgNegative: "Amounts and per-mill values cannot be negative.",
      msgCalcDone: "Calculation complete. Reports are ready to download.",
      msgRoundDone: "Bills rounded. Reports are ready to download.",
      msgPdfDone: "PDF report downloaded.",
      msgExcelDone: "Excel report downloaded.",
      msgPdfWorking: "Preparing PDF report…",
      msgLibraryMissing: "An export library did not load. Check your internet connection and reload the page.",
      msgExportError: "Could not create the report: {0}",
      reportTitle: "Building Fees Report",
      reportApartment: "Apartment",
      reportName: "Tenant Name",
      reportPerMill: "Per Mill",
      reportBill: "Bill (€)",
      reportTotal: "Total Bill:",
      reportExpense: "Expense",
      reportAmount: "Amount (€)",
      reportMethod: "Splitting Method",
      reportNote: "Note:"
    },
    gr: {
      homePage: "Κεντρική σελίδα",
      appTitle: "Υπολογισμός Κοινοχρήστων",
      labelMonth: "Μήνας",
      labelYear: "Έτος",
      labelNote: "Σημείωση",
      sectionTenants: "Διαμερίσματα",
      sectionExpenses: "Έξοδα",
      colApartment: "Διαμ.",
      colName: "Όνομα",
      colPerMill: "Χιλιοστά",
      colOptional1: "Προαιρ. Χιλ.",
      colOptional2: "Προαιρ. Χιλ. 2",
      colBill: "Ποσό (€)",
      colExpenseName: "Όνομα",
      colAmount: "Ποσό (€)",
      colSplitting: "Μέθοδος Μοιράσματος",
      labelTotalExpenses: "Σύνολο Εξόδων:",
      labelTotalBill: "Σύνολο Χρεώσεων:",
      splitPerMill: "Χιλιοστά",
      splitEqual: "Ισόποσα",
      splitOptional1: "Προαιρετικά Χιλιοστά",
      splitOptional2: "Προαιρετικά Χιλιοστά 2",
      btnCalculate: "Υπολογισμός",
      btnRound10: "Στρογγυλοποίηση €0,10",
      btnRound50: "Στρογγυλοποίηση €0,50",
      btnPdf: "Λήψη PDF",
      btnExcel: "Λήψη Excel",
      privacyNote: "Τα δεδομένα μένουν σε αυτό το πρόγραμμα περιήγησης και δεν αποστέλλονται ή αποθηκεύονται.",
      msgReady: "Έτοιμο. Εισάγετε δεδομένα και πατήστε Υπολογισμός.",
      msgChanged: "Τα δεδομένα άλλαξαν. Κάντε ξανά υπολογισμό πριν από τη λήψη.",
      msgZeroExpenses: "Το σύνολο των εξόδων δεν μπορεί να είναι 0.",
      msgPerMillError: "Τα χιλιοστά πρέπει να αθροίζουν 1000. Τωρινό σύνολο: {0}",
      msgOptional1Error: "Τα προαιρετικά χιλιοστά πρέπει να είναι 0 ή 1000. Τωρινό σύνολο: {0}",
      msgOptional2Error: "Τα προαιρετικά χιλιοστά 2 πρέπει να είναι 0 ή 1000. Τωρινό σύνολο: {0}",
      msgInvalidInput: "Εισάγετε έγκυρους αριθμούς στα ποσά και στα χιλιοστά.",
      msgNegative: "Τα ποσά και τα χιλιοστά δεν μπορούν να είναι αρνητικά.",
      msgCalcDone: "Ο υπολογισμός ολοκληρώθηκε. Μπορείτε να κατεβάσετε τις αναφορές.",
      msgRoundDone: "Οι χρεώσεις στρογγυλοποιήθηκαν. Μπορείτε να κατεβάσετε τις αναφορές.",
      msgPdfDone: "Έγινε λήψη της αναφοράς PDF.",
      msgExcelDone: "Έγινε λήψη της αναφοράς Excel.",
      msgPdfWorking: "Δημιουργείται η αναφορά PDF…",
      msgLibraryMissing: "Δεν φορτώθηκε μια βιβλιοθήκη εξαγωγής. Ελέγξτε τη σύνδεσή σας και ανανεώστε τη σελίδα.",
      msgExportError: "Δεν ήταν δυνατή η δημιουργία της αναφοράς: {0}",
      reportTitle: "Αναφορά Κοινοχρήστων",
      reportApartment: "Διαμέρισμα",
      reportName: "Όνομα",
      reportPerMill: "Χιλιοστά",
      reportBill: "Ποσό (€)",
      reportTotal: "Σύνολο Χρεώσεων:",
      reportExpense: "Έξοδο",
      reportAmount: "Ποσό (€)",
      reportMethod: "Μέθοδος Μοιράσματος",
      reportNote: "Σημείωση:"
    }
  };

  const tenants = Array.from({ length: tenantCount }, (_, index) => ({
    name: `Apartment ${index + 1}`,
    perMill: String(tenantWeights[index]),
    optionalPerMill: "0",
    optionalPerMill2: "0",
    bill: null
  }));
  const expenses = Array.from({ length: expenseCount }, () => ({
    name: "",
    amount: "",
    method: "perMill"
  }));

  let language = "en";
  let calculated = false;
  let currentStatus = { key: "msgReady", kind: "info", args: [] };

  const tenantsBody = document.getElementById("tenants-body");
  const expensesBody = document.getElementById("expenses-body");
  const statusElement = document.getElementById("status-message");
  const pdfReport = document.getElementById("pdf-report");
  const splitMethods = ["perMill", "equal", "optionalPerMill", "optionalPerMill2"];
  const splitLabelKeys = {
    perMill: "splitPerMill",
    equal: "splitEqual",
    optionalPerMill: "splitOptional1",
    optionalPerMill2: "splitOptional2"
  };

  function text(key) {
    return strings[language][key];
  }

  function escapeHtml(value) {
    return String(value).replace(/[&<>"']/g, character => ({
      "&": "&amp;",
      "<": "&lt;",
      ">": "&gt;",
      "\"": "&quot;",
      "'": "&#39;"
    })[character]);
  }

  function formatNumber(value) {
    return new Intl.NumberFormat(language === "gr" ? "el-GR" : "en-US", {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    }).format(value);
  }

  function parseNumber(value) {
    let normalized = String(value).trim().replace(/\s/g, "");
    if (!normalized) return 0;
    if (normalized.includes(",") && normalized.includes(".")) {
      normalized = normalized.lastIndexOf(",") > normalized.lastIndexOf(".")
        ? normalized.replace(/\./g, "").replace(",", ".")
        : normalized.replace(/,/g, "");
    } else {
      normalized = normalized.replace(",", ".");
    }
    const parsed = Number(normalized);
    return Number.isFinite(parsed) ? parsed : null;
  }

  function showStatus(message, kind = "info") {
    statusElement.textContent = message;
    statusElement.dataset.kind = kind;
  }

  function setStatus(key, kind = "info", args = []) {
    let message = text(key);
    args.forEach((value, index) => {
      message = message.replace(`{${index}}`, value);
    });
    currentStatus = { key, kind, args };
    showStatus(message, kind);
  }

  function makeInput(kind, index, field, value, labelKey, className = "") {
    const label = `${text(labelKey)} ${index + 1}`;
    return `<input class="cell-input ${className}" type="text" inputmode="decimal" autocomplete="off"
      data-kind="${kind}" data-index="${index}" data-field="${field}"
      aria-label="${escapeHtml(label)}" value="${escapeHtml(value)}">`;
  }

  function renderRows() {
    tenantsBody.innerHTML = tenants.map((tenant, index) => `
      <tr>
        <td class="apartment-cell">${index + 1}</td>
        <td class="tenant-name-cell">
          <input class="cell-input" type="text" autocomplete="off" data-kind="tenant" data-index="${index}"
            data-field="name" aria-label="${escapeHtml(text("colName"))} ${index + 1}" value="${escapeHtml(tenant.name)}">
        </td>
        <td class="number-cell">${makeInput("tenant", index, "perMill", tenant.perMill, "colPerMill")}</td>
        <td class="number-cell">${makeInput("tenant", index, "optionalPerMill", tenant.optionalPerMill, "colOptional1")}</td>
        <td class="number-cell">${makeInput("tenant", index, "optionalPerMill2", tenant.optionalPerMill2, "colOptional2")}</td>
        <td class="bill-cell" data-bill-index="${index}">${tenant.bill === null ? "—" : `${formatNumber(tenant.bill)} €`}</td>
      </tr>`).join("");

    expensesBody.innerHTML = expenses.map((expense, index) => `
      <tr>
        <td class="expense-name-cell">
          <input class="cell-input" type="text" autocomplete="off" data-kind="expense" data-index="${index}"
            data-field="name" aria-label="${escapeHtml(text("colExpenseName"))} ${index + 1}" value="${escapeHtml(expense.name)}">
        </td>
        <td class="number-cell">${makeInput("expense", index, "amount", expense.amount, "colAmount")}</td>
        <td class="split-cell">
          <select class="cell-select" data-kind="expense" data-index="${index}" data-field="method"
            aria-label="${escapeHtml(text("colSplitting"))} ${index + 1}">
            ${splitMethods.map(method => `<option value="${method}" ${expense.method === method ? "selected" : ""}>${escapeHtml(text(splitLabelKeys[method]))}</option>`).join("")}
          </select>
        </td>
      </tr>`).join("");
  }

  function applyLanguage() {
    document.documentElement.lang = language === "gr" ? "el" : "en";
    document.querySelectorAll("[data-i18n]").forEach(element => {
      const key = element.dataset.i18n;
      if (strings[language][key]) element.textContent = text(key);
    });
    document.querySelectorAll("[data-language]").forEach(button => {
      const active = button.dataset.language === language;
      button.classList.toggle("active", active);
      button.setAttribute("aria-pressed", String(active));
    });
    renderRows();
    updateTotals();
    setStatus(currentStatus.key, currentStatus.kind, currentStatus.args);
  }

  function updateTotals() {
    const totalExpenses = expenses.reduce((sum, expense) => {
      const amount = parseNumber(expense.amount);
      return sum + (amount === null ? 0 : amount);
    }, 0);
    document.getElementById("total-expenses").textContent = `${formatNumber(totalExpenses)} €`;
    const totalBill = calculated
      ? tenants.reduce((sum, tenant) => sum + (tenant.bill || 0), 0)
      : 0;
    document.getElementById("total-bill").textContent = `${formatNumber(totalBill)} €`;
  }

  function updateActionState() {
    document.getElementById("round-ten-button").disabled = !calculated;
    document.getElementById("round-fifty-button").disabled = !calculated;
    document.getElementById("download-pdf-button").disabled = !calculated;
    document.getElementById("download-excel-button").disabled = !calculated;
  }

  function invalidateCalculation() {
    if (!calculated) return;
    calculated = false;
    tenants.forEach(tenant => { tenant.bill = null; });
    document.querySelectorAll("[data-bill-index]").forEach(cell => { cell.textContent = "—"; });
    updateTotals();
    updateActionState();
    setStatus("msgChanged", "info");
  }

  function handleTableEdit(event) {
    const input = event.target.closest("[data-kind][data-index][data-field]");
    if (!input) return;
    const rows = input.dataset.kind === "tenant" ? tenants : expenses;
    rows[Number(input.dataset.index)][input.dataset.field] = input.value;
    invalidateCalculation();
    updateTotals();
  }

  function validateAndReadValues() {
    const tenantValues = tenants.map(tenant => ({
      perMill: parseNumber(tenant.perMill),
      optionalPerMill: parseNumber(tenant.optionalPerMill),
      optionalPerMill2: parseNumber(tenant.optionalPerMill2)
    }));
    const expenseValues = expenses.map(expense => ({
      amount: parseNumber(expense.amount),
      method: expense.method
    }));
    const numericValues = [
      ...tenantValues.flatMap(tenant => [tenant.perMill, tenant.optionalPerMill, tenant.optionalPerMill2]),
      ...expenseValues.map(expense => expense.amount)
    ];

    if (numericValues.some(value => value === null)) {
      setStatus("msgInvalidInput", "error");
      return null;
    }
    if (numericValues.some(value => value < 0)) {
      setStatus("msgNegative", "error");
      return null;
    }

    const totalExpenses = expenseValues.reduce((sum, expense) => sum + expense.amount, 0);
    if (totalExpenses === 0) {
      setStatus("msgZeroExpenses", "error");
      return null;
    }

    const totalPerMill = tenantValues.reduce((sum, tenant) => sum + tenant.perMill, 0);
    if (Math.abs(totalPerMill - 1000) > 0.001) {
      setStatus("msgPerMillError", "error", [formatNumber(totalPerMill)]);
      return null;
    }

    const totalOptional1 = tenantValues.reduce((sum, tenant) => sum + tenant.optionalPerMill, 0);
    if (Math.abs(totalOptional1) > 0.001 && Math.abs(totalOptional1 - 1000) > 0.001) {
      setStatus("msgOptional1Error", "error", [formatNumber(totalOptional1)]);
      return null;
    }

    const totalOptional2 = tenantValues.reduce((sum, tenant) => sum + tenant.optionalPerMill2, 0);
    if (Math.abs(totalOptional2) > 0.001 && Math.abs(totalOptional2 - 1000) > 0.001) {
      setStatus("msgOptional2Error", "error", [formatNumber(totalOptional2)]);
      return null;
    }

    return { tenantValues, expenseValues };
  }

  function calculateBills() {
    const values = validateAndReadValues();
    if (!values) return;
    const tenantTotal = tenants.length;

    tenants.forEach((tenant, index) => {
      let bill = 0;
      expenses.forEach((expense, expenseIndex) => {
        const amount = values.expenseValues[expenseIndex].amount;
        const method = values.expenseValues[expenseIndex].method;
        const weights = values.tenantValues[index];
        switch (method) {
          case "perMill": bill += amount * weights.perMill / 1000; break;
          case "equal": bill += amount / tenantTotal; break;
          case "optionalPerMill": bill += amount * weights.optionalPerMill / 1000; break;
          case "optionalPerMill2": bill += amount * weights.optionalPerMill2 / 1000; break;
        }
      });
      tenant.bill = Math.ceil(bill * 100) / 100;
    });

    calculated = true;
    renderRows();
    updateTotals();
    updateActionState();
    setStatus("msgCalcDone", "success");
  }

  function roundToEvenAtOneDecimal(value) {
    const scaled = value * 10;
    const lower = Math.floor(scaled);
    const fraction = scaled - lower;
    if (Math.abs(fraction - 0.5) < 1e-9) {
      return (lower % 2 === 0 ? lower : lower + 1) / 10;
    }
    return Math.round(scaled) / 10;
  }

  function roundBillsToTen() {
    tenants.forEach(tenant => {
      const decimalPart = Math.trunc(tenant.bill * 100) % 10;
      if (decimalPart >= 2) {
        tenant.bill = roundToEvenAtOneDecimal(tenant.bill + 0.03);
      }
    });
    renderRows();
    updateTotals();
    setStatus("msgRoundDone", "success");
  }

  function roundBillsToFifty() {
    tenants.forEach(tenant => {
      const decimalPart = Math.trunc(tenant.bill * 100) % 100;
      if (decimalPart !== 0 && decimalPart !== 50) {
        tenant.bill = Math.ceil(tenant.bill * 2) / 2;
      }
    });
    renderRows();
    updateTotals();
    setStatus("msgRoundDone", "success");
  }

  function reportFilename(extension) {
    const month = document.getElementById("month").value.trim();
    const year = document.getElementById("year").value.trim();
    const safePart = value => value.replace(/[<>:"/\\|?*\u0000-\u001f]/g, "").replace(/\s+/g, "_");
    const stamp = [safePart(month), safePart(year)].filter(Boolean).join("_") || "report";
    return `building_fees_report_${stamp}.${extension}`;
  }

  function localizedMethod(method) {
    return text(splitLabelKeys[method]);
  }

  function downloadExcel() {
    if (!calculated) return;
    if (!window.XLSX) {
      setStatus("msgLibraryMissing", "error");
      return;
    }

    const rows = [
      [`${text("reportTitle")} — ${document.getElementById("month").value} ${document.getElementById("year").value}`],
      [],
      [text("reportApartment"), text("reportName"), text("reportPerMill"), text("colOptional1"), text("colOptional2"), text("reportBill")]
    ];
    tenants.forEach((tenant, index) => {
      rows.push([
        index + 1,
        tenant.name,
        parseNumber(tenant.perMill),
        parseNumber(tenant.optionalPerMill),
        parseNumber(tenant.optionalPerMill2),
        Math.round(tenant.bill * 100) / 100
      ]);
    });
    rows.push([], ["", "", "", "", text("reportTotal"), Math.round(tenants.reduce((sum, tenant) => sum + tenant.bill, 0) * 100) / 100]);
    rows.push([], [], [text("reportExpense"), text("reportAmount"), text("reportMethod")]);
    expenses.forEach(expense => {
      rows.push([expense.name, parseNumber(expense.amount), localizedMethod(expense.method)]);
    });
    const note = document.getElementById("note").value.trim();
    if (note) rows.push([], [`${text("reportNote")} ${note}`]);

    const sheet = window.XLSX.utils.aoa_to_sheet(rows);
    sheet["!merges"] = [{ s: { r: 0, c: 0 }, e: { r: 0, c: 5 } }];
    sheet["!cols"] = [{ wch: 16 }, { wch: 26 }, { wch: 16 }, { wch: 18 }, { wch: 20 }, { wch: 16 }];
    const workbook = window.XLSX.utils.book_new();
    window.XLSX.utils.book_append_sheet(workbook, sheet, "Building Fees");
    window.XLSX.writeFile(workbook, reportFilename("xlsx"));
    setStatus("msgExcelDone", "success");
  }

  function buildPdfMarkup() {
    const month = escapeHtml(document.getElementById("month").value);
    const year = escapeHtml(document.getElementById("year").value);
    const tenantRows = tenants.map((tenant, index) => `
      <tr><td>${index + 1}</td><td>${escapeHtml(tenant.name)}</td>
      <td>${escapeHtml(tenant.perMill)}</td><td>${formatNumber(tenant.bill)} €</td></tr>`).join("");
    const expenseRows = expenses.map(expense => `
      <tr><td>${escapeHtml(expense.name)}</td><td>${escapeHtml(expense.amount)}</td>
      <td>${escapeHtml(localizedMethod(expense.method))}</td></tr>`).join("");
    const totalBill = tenants.reduce((sum, tenant) => sum + tenant.bill, 0);
    const note = document.getElementById("note").value.trim();

    return `<div class="pdf-sheet">
      <h2>${escapeHtml(text("reportTitle"))} — ${month} ${year}</h2>
      <table>
        <thead><tr><th>${escapeHtml(text("reportApartment"))}</th><th>${escapeHtml(text("reportName"))}</th>
          <th>${escapeHtml(text("reportPerMill"))}</th><th>${escapeHtml(text("reportBill"))}</th></tr></thead>
        <tbody>${tenantRows}<tr><td colspan="3" class="pdf-total">${escapeHtml(text("reportTotal"))}</td>
          <td class="pdf-total">${formatNumber(totalBill)} €</td></tr></tbody>
      </table>
      <table class="expense-table">
        <thead><tr><th>${escapeHtml(text("reportExpense"))}</th><th>${escapeHtml(text("reportAmount"))}</th>
          <th>${escapeHtml(text("reportMethod"))}</th></tr></thead><tbody>${expenseRows}</tbody>
      </table>
      ${note ? `<p class="pdf-note">${escapeHtml(text("reportNote"))} ${escapeHtml(note)}</p>` : ""}
    </div>`;
  }

  async function downloadPdf() {
    if (!calculated) return;
    if (typeof window.html2canvas !== "function" || typeof window.jspdf?.jsPDF !== "function") {
      setStatus("msgLibraryMissing", "error");
      return;
    }

    pdfReport.innerHTML = buildPdfMarkup();
    pdfReport.hidden = false;
    setStatus("msgPdfWorking", "info");
    try {
      await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
      const sheet = pdfReport.querySelector(".pdf-sheet");
      const canvas = await window.html2canvas(sheet, {
        scale: 2,
        useCORS: true,
        backgroundColor: "#ffffff",
        logging: false
      });
      if (canvas.width === 0 || canvas.height === 0) {
        throw new Error("The report could not be rendered.");
      }
      const pixels = canvas.getContext("2d").getImageData(0, 0, canvas.width, canvas.height).data;
      let hasVisibleContent = false;
      for (let index = 0; index < pixels.length; index += 4) {
        if (pixels[index] < 245 || pixels[index + 1] < 245 || pixels[index + 2] < 245) {
          hasVisibleContent = true;
          break;
        }
      }
      if (!hasVisibleContent) {
        throw new Error("The report rendered blank. Please try downloading it again.");
      }

      const pdf = new window.jspdf.jsPDF({ unit: "mm", format: "a4", orientation: "portrait" });
      const margin = 10;
      const pageWidth = pdf.internal.pageSize.getWidth();
      const pageHeight = pdf.internal.pageSize.getHeight();
      const contentWidth = pageWidth - margin * 2;
      const contentHeight = pageHeight - margin * 2;
      const sourcePageHeight = Math.floor(canvas.width * contentHeight / contentWidth);
      let sourceTop = 0;
      let isFirstPage = true;

      while (sourceTop < canvas.height) {
        const sliceHeight = Math.min(sourcePageHeight, canvas.height - sourceTop);
        const slice = document.createElement("canvas");
        slice.width = canvas.width;
        slice.height = sliceHeight;
        slice.getContext("2d").drawImage(
          canvas,
          0, sourceTop, canvas.width, sliceHeight,
          0, 0, canvas.width, sliceHeight
        );
        const imageHeight = sliceHeight * contentWidth / canvas.width;
        if (!isFirstPage) pdf.addPage();
        pdf.addImage(slice.toDataURL("image/jpeg", 0.96), "JPEG", margin, margin, contentWidth, imageHeight);
        sourceTop += sliceHeight;
        isFirstPage = false;
      }

      pdf.save(reportFilename("pdf"));
      setStatus("msgPdfDone", "success");
    } catch (error) {
      setStatus("msgExportError", "error", [error instanceof Error ? error.message : String(error)]);
    } finally {
      pdfReport.hidden = true;
      pdfReport.innerHTML = "";
    }
  }

  document.getElementById("calculate-button").addEventListener("click", calculateBills);
  document.getElementById("round-ten-button").addEventListener("click", roundBillsToTen);
  document.getElementById("round-fifty-button").addEventListener("click", roundBillsToFifty);
  document.getElementById("download-excel-button").addEventListener("click", downloadExcel);
  document.getElementById("download-pdf-button").addEventListener("click", downloadPdf);
  tenantsBody.addEventListener("input", handleTableEdit);
  tenantsBody.addEventListener("change", handleTableEdit);
  expensesBody.addEventListener("input", handleTableEdit);
  expensesBody.addEventListener("change", handleTableEdit);

  document.querySelectorAll("[data-language]").forEach(button => {
    button.addEventListener("click", () => {
      language = button.dataset.language;
      applyLanguage();
    });
  });

  const now = new Date();
  document.getElementById("month").value = now.toLocaleString("en-US", { month: "long" });
  document.getElementById("year").value = String(now.getFullYear());
  renderRows();
  applyLanguage();
  setStatus("msgReady");
  updateActionState();
})();
