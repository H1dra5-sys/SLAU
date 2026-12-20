using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SlauSolverApp {
  public partial class Slau : Form {
    private Dictionary<string, double[]> _computedVectors = new Dictionary<string, double[]>();

    public Slau() {
      InitializeComponent();
      for (int idx = 0; idx < clbMethods.Items.Count; idx++) {
        clbMethods.SetItemChecked(idx, true);
      }
      RebuildInputGrid((int)numDimension.Value);
    }

    private void NumDimension_ValueChanged(object sender, EventArgs e) {
      RebuildInputGrid((int)numDimension.Value);
    }

    private void RebuildInputGrid(int dim) {
      dgvInput.Columns.Clear();
      dgvInput.Rows.Clear();

      for (int col = 0; col < dim; col++) {
        int colIdx = dgvInput.Columns.Add($"colA{col}", $"A{col + 1}");
        dgvInput.Columns[colIdx].Width = 62;
        dgvInput.Columns[colIdx].SortMode = DataGridViewColumnSortMode.NotSortable;
      }

      int colB = dgvInput.Columns.Add("colB", "B");
      dgvInput.Columns[colB].Width = 74;
      dgvInput.Columns[colB].SortMode = DataGridViewColumnSortMode.NotSortable;
      dgvInput.Columns[colB].DefaultCellStyle.BackColor = Color.FromArgb(232, 244, 255);

      dgvInput.Rows.Add(dim);
      for (int row = 0; row < dim; row++) {
        dgvInput.Rows[row].HeaderCell.Value = (row + 1).ToString();
      }

      dgvResult.Columns.Clear();
      dgvResult.Rows.Clear();
      lvTimings.Items.Clear();
      _computedVectors.Clear();
    }

    private async void MiSolve_Click(object sender, EventArgs e) {
      try {
        bool useGauss = clbMethods.GetItemChecked(0);
        bool useJordan = clbMethods.GetItemChecked(1);
        bool useCramer = clbMethods.GetItemChecked(2);

        if (!useGauss && !useJordan && !useCramer)
          throw new Exception("Отметьте хотя бы один метод в списке слева.");

        int dim = (int)numDimension.Value;
        double[,] matrixA = ExtractMatrixA(dim);
        double[] vectorB = ExtractVectorB(dim);

        // Система A*X + B = 0 приводится к виду A*X = -B
        double[] rightSide = new double[dim];
        for (int row = 0; row < dim; row++) {
          rightSide[row] = -vectorB[row];
        }

        miSolve.Enabled = false;
        lvTimings.Items.Clear();

        List<Task<MethodOutcome>> tasks = new List<Task<MethodOutcome>>();
        if (useGauss) {
          tasks.Add(Task.Run(() => ExecuteMethod("Гаусс", () => LinearSystemSolver.ByGauss(matrixA, rightSide))));
        }
        if (useJordan) {
          tasks.Add(Task.Run(() => ExecuteMethod("Жордан–Гаусс", () => LinearSystemSolver.ByJordanGauss(matrixA, rightSide))));
        }
        if (useCramer) {
          tasks.Add(Task.Run(() => ExecuteMethod("Крамер", () => LinearSystemSolver.ByCramer(matrixA, rightSide))));
        }

        MethodOutcome[] outcomes = await Task.WhenAll(tasks);

        _computedVectors.Clear();
        dgvResult.Columns.Clear();
        dgvResult.Rows.Clear();

        dgvResult.Columns.Add("colVar", "Переменная");
        dgvResult.Columns[0].Width = 95;

        foreach (MethodOutcome outcome in outcomes) {
          _computedVectors[outcome.Name] = outcome.Solution;
          int idx = dgvResult.Columns.Add($"col_{outcome.Name}", outcome.Name);
          dgvResult.Columns[idx].Width = 140;

          ListViewItem item = new ListViewItem(outcome.Name);
          item.SubItems.Add(outcome.Milliseconds.ToString("F3"));
          lvTimings.Items.Add(item);
        }

        for (int row = 0; row < dim; row++) {
          List<object> rowValues = new List<object> { $"x{row + 1}" };
          foreach (MethodOutcome outcome in outcomes) {
            rowValues.Add(outcome.Solution[row].ToString("F6"));
          }
          dgvResult.Rows.Add(rowValues.ToArray());
        }

        tabsMain.SelectedTab = tabResult;
      } catch (Exception ex) {
        MessageBox.Show(ex.Message, "Ошибка расчёта", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      } finally {
        miSolve.Enabled = true;
      }
    }

    private static MethodOutcome ExecuteMethod(string name, Func<double[]> solver) {
      Stopwatch timer = Stopwatch.StartNew();
      double[] vector = solver();
      timer.Stop();
      return new MethodOutcome {
        Name = name,
        Solution = vector,
        Milliseconds = timer.Elapsed.TotalMilliseconds
      };
    }

    private double[,] ExtractMatrixA(int dim) {
      double[,] matrix = new double[dim, dim];
      for (int row = 0; row < dim; row++) {
        for (int col = 0; col < dim; col++) {
          string raw = dgvInput.Rows[row].Cells[col].Value?.ToString();
          if (!TryReadNumber(raw, out double val))
            throw new Exception($"Ошибка в ячейке A[{row + 1}, {col + 1}]. Введите вещественное число.");
          matrix[row, col] = val;
        }
      }
      return matrix;
    }

    private double[] ExtractVectorB(int dim) {
      double[] vector = new double[dim];
      for (int row = 0; row < dim; row++) {
        string raw = dgvInput.Rows[row].Cells[dim].Value?.ToString();
        if (!TryReadNumber(raw, out double val))
          throw new Exception($"Ошибка в ячейке B[{row + 1}]. Введите вещественное число.");
        vector[row] = val;
      }
      return vector;
    }

    private void MiRandomize_Click(object sender, EventArgs e) {
      int dim = (int)numDimension.Value;
      Random rnd = new Random();

      for (int row = 0; row < dim; row++) {
        double sumAbs = 0;
        for (int col = 0; col < dim; col++) {
          if (row == col) continue;
          int num = rnd.Next(-9, 10);
          sumAbs += Math.Abs(num);
          dgvInput.Rows[row].Cells[col].Value = num.ToString();
        }
        int diag = (int)sumAbs + rnd.Next(2, 10);
        if (rnd.Next(2) == 0) diag = -diag;
        dgvInput.Rows[row].Cells[row].Value = diag.ToString();
        dgvInput.Rows[row].Cells[dim].Value = rnd.Next(-25, 26).ToString();
      }

      tabsMain.SelectedTab = tabInput;
    }

    private void MiImportFile_Click(object sender, EventArgs e) {
      using (OpenFileDialog dialog = new OpenFileDialog()) {
        dialog.Filter = "Таблицы и текст (*.xlsx;*.csv;*.txt)|*.xlsx;*.csv;*.txt|Все файлы (*.*)|*.*";
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try {
          List<double[]> rows = Path.GetExtension(dialog.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
            ? ReadXlsxRows(dialog.FileName)
            : ParseTextRows(File.ReadAllLines(dialog.FileName));

          LoadIntoGrid(rows);
        } catch (Exception ex) {
          MessageBox.Show($"Не удалось загрузить файл: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
      }
    }

    private void MiImportGoogle_Click(object sender, EventArgs e) {
      string link = PromptGoogleUrl();
      if (string.IsNullOrWhiteSpace(link)) return;

      try {
        Match match = Regex.Match(link, @"/spreadsheets/d/([a-zA-Z0-9-_]+)");
        if (!match.Success)
          throw new Exception("Ссылка не похожа на адрес Google Таблицы.");

        string exportUrl = $"https://docs.google.com/spreadsheets/d/{match.Groups[1].Value}/export?format=csv";
        using (WebClient client = new WebClient { Encoding = Encoding.UTF8 }) {
          string csv = client.DownloadString(exportUrl);
          List<double[]> rows = ParseTextRows(csv.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries));
          LoadIntoGrid(rows);
        }
      } catch (Exception ex) {
        MessageBox.Show($"Не удалось загрузить Google Таблицу: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void LoadIntoGrid(List<double[]> rows) {
      int dim = rows.Count;
      if (dim < 2 || dim > 50)
        throw new Exception($"Ожидается от 2 до 50 строк, получено: {dim}.");

      foreach (double[] row in rows) {
        if (row.Length < dim + 1)
          throw new Exception($"В каждой строке должно быть минимум {dim + 1} чисел (N столбцов A и столбец B).");
      }

      numDimension.Value = dim;
      RebuildInputGrid(dim);

      for (int row = 0; row < dim; row++) {
        for (int col = 0; col <= dim; col++) {
          dgvInput.Rows[row].Cells[col].Value = rows[row][col].ToString("G");
        }
      }
      tabsMain.SelectedTab = tabInput;
    }

    private void MiExportCsv_Click(object sender, EventArgs e) {
      try {
        int dim = (int)numDimension.Value;
        double[,] matrixA = ExtractMatrixA(dim);
        double[] vectorB = ExtractVectorB(dim);

        using (SaveFileDialog saveDialog = new SaveFileDialog()) {
          saveDialog.Filter = "Таблица Excel (CSV)|*.csv";
          saveDialog.FileName = "SLAU_Export.csv";
          if (saveDialog.ShowDialog() != DialogResult.OK) return;

          StringBuilder sb = new StringBuilder();
          List<string> headers = new List<string>();
          for (int col = 0; col < dim; col++) headers.Add($"A{col + 1}");
          headers.Add("B");
          foreach (string methodName in _computedVectors.Keys) {
            headers.Add($"X ({methodName})");
          }
          sb.AppendLine(string.Join(";", headers));

          for (int row = 0; row < dim; row++) {
            List<string> line = new List<string>();
            for (int col = 0; col < dim; col++) line.Add(matrixA[row, col].ToString("G"));
            line.Add(vectorB[row].ToString("G"));
            foreach (double[] vec in _computedVectors.Values) {
              line.Add(vec[row].ToString("F6"));
            }
            sb.AppendLine(string.Join(";", line));
          }

          File.WriteAllText(saveDialog.FileName, sb.ToString(), new UTF8Encoding(true));
          MessageBox.Show("Таблица успешно сохранена.", "Экспорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
      } catch (Exception ex) {
        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      }
    }

    private void MiReset_Click(object sender, EventArgs e) {
      RebuildInputGrid((int)numDimension.Value);
      tabsMain.SelectedTab = tabInput;
    }

    private void MiQuit_Click(object sender, EventArgs e) {
      Close();
    }

    private string PromptGoogleUrl() {
      using (Form modal = new Form()) {
        modal.Text = "Импорт из Google Таблиц";
        modal.FormBorderStyle = FormBorderStyle.FixedDialog;
        modal.StartPosition = FormStartPosition.CenterParent;
        modal.ClientSize = new Size(440, 108);
        modal.MaximizeBox = false;
        modal.MinimizeBox = false;

        Label lbl = new Label { Text = "Ссылка на таблицу (доступ по ссылке, N столбцов A + 1 столбец B):", Left = 12, Top = 12, AutoSize = true };
        TextBox box = new TextBox { Left = 12, Top = 36, Width = 414 };
        Button btnOk = new Button { Text = "Загрузить", Left = 266, Top = 70, Width = 80, DialogResult = DialogResult.OK };
        Button btnCancel = new Button { Text = "Отмена", Left = 352, Top = 70, Width = 74, DialogResult = DialogResult.Cancel };

        modal.Controls.AddRange(new Control[] { lbl, box, btnOk, btnCancel });
        modal.AcceptButton = btnOk;
        modal.CancelButton = btnCancel;

        return modal.ShowDialog(this) == DialogResult.OK ? box.Text.Trim() : null;
      }
    }

    private static List<double[]> ParseTextRows(string[] lines) {
      List<double[]> rows = new List<double[]>();
      foreach (string line in lines) {
        string[] tokens = line.Split(new[] { ';', '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        List<double> values = new List<double>();
        foreach (string token in tokens) {
          if (TryReadNumber(token, out double num)) values.Add(num);
        }
        if (values.Count >= 3) rows.Add(values.ToArray());
      }
      return rows;
    }

    private static List<double[]> ReadXlsxRows(string filePath) {
      List<double[]> rows = new List<double[]>();
      XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

      using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
      using (ZipArchive archive = new ZipArchive(fs, ZipArchiveMode.Read)) {
        List<string> sharedStrings = new List<string>();
        ZipArchiveEntry ssEntry = archive.GetEntry("xl/sharedStrings.xml");
        if (ssEntry != null) {
          using (Stream stream = ssEntry.Open()) {
            XDocument doc = XDocument.Load(stream);
            foreach (XElement si in doc.Descendants(ns + "si")) {
              sharedStrings.Add(string.Concat(si.Descendants(ns + "t").Select(t => t.Value)));
            }
          }
        }

        ZipArchiveEntry sheetEntry = archive.GetEntry("xl/worksheets/sheet1.xml")
          ?? archive.Entries.FirstOrDefault(en => en.FullName.StartsWith("xl/worksheets/sheet") && en.FullName.EndsWith(".xml"));
        if (sheetEntry == null) return rows;

        using (Stream stream = sheetEntry.Open()) {
          XDocument doc = XDocument.Load(stream);
          foreach (XElement rowEl in doc.Descendants(ns + "row")) {
            List<double> values = new List<double>();
            foreach (XElement cellEl in rowEl.Elements(ns + "c")) {
              string cellType = (string)cellEl.Attribute("t");
              string text = null;
              if (cellType == "s") {
                string rawIdx = (string)cellEl.Element(ns + "v");
                if (int.TryParse(rawIdx, out int idx) && idx >= 0 && idx < sharedStrings.Count) {
                  text = sharedStrings[idx];
                }
              } else if (cellType == "inlineStr") {
                XElement isEl = cellEl.Element(ns + "is");
                if (isEl != null) text = string.Concat(isEl.Descendants(ns + "t").Select(t => t.Value));
              } else {
                text = (string)cellEl.Element(ns + "v");
              }

              if (TryReadNumber(text, out double num)) values.Add(num);
            }
            if (values.Count >= 3) rows.Add(values.ToArray());
          }
        }
      }
      return rows;
    }

    private static bool TryReadNumber(string text, out double value) {
      value = 0;
      if (string.IsNullOrWhiteSpace(text)) return false;
      string normalized = text.Trim().Replace(',', '.');
      if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return false;
      return !double.IsNaN(value) && !double.IsInfinity(value);
    }
  }

  internal class MethodOutcome {
    public string Name { get; set; }
    public double[] Solution { get; set; }
    public double Milliseconds { get; set; }
  }

  internal static class LinearSystemSolver {
    public static double[] ByGauss(double[,] a, double[] b) {
      int size = b.Length;
      double[,] mat = (double[,])a.Clone();
      double[] rhs = (double[])b.Clone();

      for (int step = 0; step < size; step++) {
        int bestRow = step;
        for (int row = step + 1; row < size; row++) {
          if (Math.Abs(mat[row, step]) > Math.Abs(mat[bestRow, step])) bestRow = row;
        }

        if (Math.Abs(mat[bestRow, step]) < 1e-12)
          throw new Exception("Система вырождена (определитель равен 0).");

        if (bestRow != step) {
          SwapRows(mat, rhs, step, bestRow, size);
        }

        for (int row = step + 1; row < size; row++) {
          double coeff = mat[row, step] / mat[step, step];
          for (int col = step; col < size; col++) {
            mat[row, col] -= coeff * mat[step, col];
          }
          rhs[row] -= coeff * rhs[step];
        }
      }

      double[] result = new double[size];
      for (int row = size - 1; row >= 0; row--) {
        double total = rhs[row];
        for (int col = row + 1; col < size; col++) {
          total -= mat[row, col] * result[col];
        }
        result[row] = total / mat[row, row];
      }
      return result;
    }

    public static double[] ByJordanGauss(double[,] a, double[] b) {
      int size = b.Length;
      double[,] mat = (double[,])a.Clone();
      double[] rhs = (double[])b.Clone();

      for (int step = 0; step < size; step++) {
        int bestRow = step;
        for (int row = step + 1; row < size; row++) {
          if (Math.Abs(mat[row, step]) > Math.Abs(mat[bestRow, step])) bestRow = row;
        }

        if (Math.Abs(mat[bestRow, step]) < 1e-12)
          throw new Exception("Система вырождена (определитель равен 0).");

        if (bestRow != step) {
          SwapRows(mat, rhs, step, bestRow, size);
        }

        double divisor = mat[step, step];
        for (int col = 0; col < size; col++) mat[step, col] /= divisor;
        rhs[step] /= divisor;

        for (int row = 0; row < size; row++) {
          if (row == step) continue;
          double factor = mat[row, step];
          for (int col = 0; col < size; col++) {
            mat[row, col] -= factor * mat[step, col];
          }
          rhs[row] -= factor * rhs[step];
        }
      }

      return rhs;
    }

    public static double[] ByCramer(double[,] a, double[] b) {
      int size = b.Length;
      double mainDet = CalcDeterminant(a);
      if (Math.Abs(mainDet) < 1e-12)
        throw new Exception("Определитель матрицы A равен 0, метод Крамера неприменим.");

      double[] result = new double[size];
      for (int targetCol = 0; targetCol < size; targetCol++) {
        double[,] replaced = (double[,])a.Clone();
        for (int row = 0; row < size; row++) {
          replaced[row, targetCol] = b[row];
        }
        result[targetCol] = CalcDeterminant(replaced) / mainDet;
      }
      return result;
    }

    private static double CalcDeterminant(double[,] source) {
      int size = source.GetLength(0);
      double[,] mat = (double[,])source.Clone();
      double det = 1.0;

      for (int step = 0; step < size; step++) {
        int bestRow = step;
        for (int row = step + 1; row < size; row++) {
          if (Math.Abs(mat[row, step]) > Math.Abs(mat[bestRow, step])) bestRow = row;
        }

        if (Math.Abs(mat[bestRow, step]) < 1e-12) return 0.0;

        if (bestRow != step) {
          for (int col = step; col < size; col++) {
            double tmp = mat[step, col];
            mat[step, col] = mat[bestRow, col];
            mat[bestRow, col] = tmp;
          }
          det = -det;
        }

        det *= mat[step, step];
        for (int row = step + 1; row < size; row++) {
          double coeff = mat[row, step] / mat[step, step];
          for (int col = step + 1; col < size; col++) {
            mat[row, col] -= coeff * mat[step, col];
          }
        }
      }
      return det;
    }

    private static void SwapRows(double[,] mat, double[] rhs, int firstRow, int secondRow, int size) {
      for (int col = 0; col < size; col++) {
        double tmp = mat[firstRow, col];
        mat[firstRow, col] = mat[secondRow, col];
        mat[secondRow, col] = tmp;
      }
      double tmpRhs = rhs[firstRow];
      rhs[firstRow] = rhs[secondRow];
      rhs[secondRow] = tmpRhs;
    }
  }
}

