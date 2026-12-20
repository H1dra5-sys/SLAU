namespace SlauSolverApp {
  partial class Slau {
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Код, автоматически созданный конструктором форм Windows

    private void InitializeComponent() {
      this.menuBar = new System.Windows.Forms.MenuStrip();
      this.miFile = new System.Windows.Forms.ToolStripMenuItem();
      this.miImportFile = new System.Windows.Forms.ToolStripMenuItem();
      this.miImportGoogle = new System.Windows.Forms.ToolStripMenuItem();
      this.miExportCsv = new System.Windows.Forms.ToolStripMenuItem();
      this.miQuit = new System.Windows.Forms.ToolStripMenuItem();
      this.miActions = new System.Windows.Forms.ToolStripMenuItem();
      this.miSolve = new System.Windows.Forms.ToolStripMenuItem();
      this.miRandomize = new System.Windows.Forms.ToolStripMenuItem();
      this.miReset = new System.Windows.Forms.ToolStripMenuItem();
      this.pnlSidebar = new System.Windows.Forms.Panel();
      this.lvTimings = new System.Windows.Forms.ListView();
      this.colMethod = new System.Windows.Forms.ColumnHeader();
      this.colMs = new System.Windows.Forms.ColumnHeader();
      this.lblTimings = new System.Windows.Forms.Label();
      this.clbMethods = new System.Windows.Forms.CheckedListBox();
      this.lblMethods = new System.Windows.Forms.Label();
      this.numDimension = new System.Windows.Forms.NumericUpDown();
      this.lblSize = new System.Windows.Forms.Label();
      this.lblFormulaInfo = new System.Windows.Forms.Label();
      this.tabsMain = new System.Windows.Forms.TabControl();
      this.tabInput = new System.Windows.Forms.TabPage();
      this.dgvInput = new System.Windows.Forms.DataGridView();
      this.tabResult = new System.Windows.Forms.TabPage();
      this.dgvResult = new System.Windows.Forms.DataGridView();
      this.menuBar.SuspendLayout();
      this.pnlSidebar.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numDimension)).BeginInit();
      this.tabsMain.SuspendLayout();
      this.tabInput.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).BeginInit();
      this.tabResult.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();
      this.SuspendLayout();

      this.menuBar.BackColor = System.Drawing.Color.FromArgb(232, 238, 245);
      this.menuBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFile,
            this.miActions});
      this.menuBar.Location = new System.Drawing.Point(0, 0);
      this.menuBar.Name = "menuBar";
      this.menuBar.Size = new System.Drawing.Size(1020, 24);
      this.menuBar.TabIndex = 0;

      this.miFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miImportFile,
            this.miImportGoogle,
            this.miExportCsv,
            this.miQuit});
      this.miFile.Name = "miFile";
      this.miFile.Size = new System.Drawing.Size(48, 20);
      this.miFile.Text = "Файл";

      this.miImportFile.Name = "miImportFile";
      this.miImportFile.Size = new System.Drawing.Size(235, 22);
      this.miImportFile.Text = "Загрузить из Excel / CSV / TXT";
      this.miImportFile.Click += new System.EventHandler(this.MiImportFile_Click);

      this.miImportGoogle.Name = "miImportGoogle";
      this.miImportGoogle.Size = new System.Drawing.Size(235, 22);
      this.miImportGoogle.Text = "Загрузить из Google Таблиц";
      this.miImportGoogle.Click += new System.EventHandler(this.MiImportGoogle_Click);

      this.miExportCsv.Name = "miExportCsv";
      this.miExportCsv.Size = new System.Drawing.Size(235, 22);
      this.miExportCsv.Text = "Экспорт (A, B, X) в Excel";
      this.miExportCsv.Click += new System.EventHandler(this.MiExportCsv_Click);

      this.miQuit.Name = "miQuit";
      this.miQuit.Size = new System.Drawing.Size(235, 22);
      this.miQuit.Text = "Выход";
      this.miQuit.Click += new System.EventHandler(this.MiQuit_Click);

      this.miActions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miSolve,
            this.miRandomize,
            this.miReset});
      this.miActions.Name = "miActions";
      this.miActions.Size = new System.Drawing.Size(57, 20);
      this.miActions.Text = "Расчёт";

      this.miSolve.Name = "miSolve";
      this.miSolve.Size = new System.Drawing.Size(175, 22);
      this.miSolve.Text = "Рассчитать СЛАУ";
      this.miSolve.Click += new System.EventHandler(this.MiSolve_Click);

      this.miRandomize.Name = "miRandomize";
      this.miRandomize.Size = new System.Drawing.Size(175, 22);
      this.miRandomize.Text = "Сгенерировать";
      this.miRandomize.Click += new System.EventHandler(this.MiRandomize_Click);

      this.miReset.Name = "miReset";
      this.miReset.Size = new System.Drawing.Size(175, 22);
      this.miReset.Text = "Очистить";
      this.miReset.Click += new System.EventHandler(this.MiReset_Click);

      this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
      this.pnlSidebar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.pnlSidebar.Controls.Add(this.lvTimings);
      this.pnlSidebar.Controls.Add(this.lblTimings);
      this.pnlSidebar.Controls.Add(this.clbMethods);
      this.pnlSidebar.Controls.Add(this.lblMethods);
      this.pnlSidebar.Controls.Add(this.numDimension);
      this.pnlSidebar.Controls.Add(this.lblSize);
      this.pnlSidebar.Controls.Add(this.lblFormulaInfo);
      this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
      this.pnlSidebar.Location = new System.Drawing.Point(0, 24);
      this.pnlSidebar.Name = "pnlSidebar";
      this.pnlSidebar.Padding = new System.Windows.Forms.Padding(12);
      this.pnlSidebar.Size = new System.Drawing.Size(280, 596);
      this.pnlSidebar.TabIndex = 1;

      this.lblFormulaInfo.AutoSize = true;
      this.lblFormulaInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
      this.lblFormulaInfo.ForeColor = System.Drawing.Color.MidnightBlue;
      this.lblFormulaInfo.Location = new System.Drawing.Point(12, 12);
      this.lblFormulaInfo.Name = "lblFormulaInfo";
      this.lblFormulaInfo.Size = new System.Drawing.Size(156, 19);
      this.lblFormulaInfo.Text = "Система: A · X + B = 0";

      this.lblSize.AutoSize = true;
      this.lblSize.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblSize.Location = new System.Drawing.Point(12, 48);
      this.lblSize.Name = "lblSize";
      this.lblSize.Size = new System.Drawing.Size(152, 17);
      this.lblSize.Text = "Размерность N (2 – 50):";

      this.numDimension.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.numDimension.Location = new System.Drawing.Point(175, 45);
      this.numDimension.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
      this.numDimension.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
      this.numDimension.Name = "numDimension";
      this.numDimension.Size = new System.Drawing.Size(85, 24);
      this.numDimension.Value = new decimal(new int[] { 3, 0, 0, 0 });
      this.numDimension.ValueChanged += new System.EventHandler(this.NumDimension_ValueChanged);

      this.lblMethods.AutoSize = true;
      this.lblMethods.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblMethods.Location = new System.Drawing.Point(12, 86);
      this.lblMethods.Name = "lblMethods";
      this.lblMethods.Size = new System.Drawing.Size(118, 17);
      this.lblMethods.Text = "Методы решения:";

      this.clbMethods.CheckOnClick = true;
      this.clbMethods.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.clbMethods.FormattingEnabled = true;
      this.clbMethods.Items.AddRange(new object[] {
            "Метод Гаусса",
            "Метод Жордана–Гаусса",
            "Метод Крамера"});
      this.clbMethods.Location = new System.Drawing.Point(12, 108);
      this.clbMethods.Name = "clbMethods";
      this.clbMethods.Size = new System.Drawing.Size(248, 76);
      this.clbMethods.TabIndex = 2;

      this.lblTimings.AutoSize = true;
      this.lblTimings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.lblTimings.Location = new System.Drawing.Point(12, 202);
      this.lblTimings.Name = "lblTimings";
      this.lblTimings.Size = new System.Drawing.Size(198, 17);
      this.lblTimings.Text = "Время выполнения (асинхронно):";

      this.lvTimings.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
      this.lvTimings.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMethod,
            this.colMs});
      this.lvTimings.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.lvTimings.FullRowSelect = true;
      this.lvTimings.GridLines = true;
      this.lvTimings.Location = new System.Drawing.Point(12, 224);
      this.lvTimings.Name = "lvTimings";
      this.lvTimings.Size = new System.Drawing.Size(248, 355);
      this.lvTimings.TabIndex = 3;
      this.lvTimings.UseCompatibleStateImageBehavior = false;
      this.lvTimings.View = System.Windows.Forms.View.Details;

      this.colMethod.Text = "Метод";
      this.colMethod.Width = 148;
      this.colMs.Text = "Время (мс)";
      this.colMs.Width = 92;

      this.tabsMain.Controls.Add(this.tabInput);
      this.tabsMain.Controls.Add(this.tabResult);
      this.tabsMain.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tabsMain.Font = new System.Drawing.Font("Segoe UI", 9.5F);
      this.tabsMain.Location = new System.Drawing.Point(280, 24);
      this.tabsMain.Name = "tabsMain";
      this.tabsMain.SelectedIndex = 0;
      this.tabsMain.Size = new System.Drawing.Size(740, 596);
      this.tabsMain.TabIndex = 2;

      this.tabInput.Controls.Add(this.dgvInput);
      this.tabInput.Location = new System.Drawing.Point(4, 26);
      this.tabInput.Name = "tabInput";
      this.tabInput.Padding = new System.Windows.Forms.Padding(6);
      this.tabInput.Size = new System.Drawing.Size(732, 566);
      this.tabInput.Text = "Ввод данных (Матрица A | Вектор B)";
      this.tabInput.UseVisualStyleBackColor = true;

      this.dgvInput.AllowUserToAddRows = false;
      this.dgvInput.AllowUserToDeleteRows = false;
      this.dgvInput.BackgroundColor = System.Drawing.Color.White;
      this.dgvInput.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvInput.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvInput.Location = new System.Drawing.Point(6, 6);
      this.dgvInput.Name = "dgvInput";
      this.dgvInput.RowHeadersWidth = 52;
      this.dgvInput.Size = new System.Drawing.Size(720, 554);

      this.tabResult.Controls.Add(this.dgvResult);
      this.tabResult.Location = new System.Drawing.Point(4, 26);
      this.tabResult.Name = "tabResult";
      this.tabResult.Padding = new System.Windows.Forms.Padding(6);
      this.tabResult.Size = new System.Drawing.Size(732, 566);
      this.tabResult.Text = "Результат (Вектор X)";
      this.tabResult.UseVisualStyleBackColor = true;

      this.dgvResult.AllowUserToAddRows = false;
      this.dgvResult.AllowUserToDeleteRows = false;
      this.dgvResult.BackgroundColor = System.Drawing.Color.White;
      this.dgvResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dgvResult.Dock = System.Windows.Forms.DockStyle.Fill;
      this.dgvResult.Location = new System.Drawing.Point(6, 6);
      this.dgvResult.Name = "dgvResult";
      this.dgvResult.ReadOnly = true;
      this.dgvResult.RowHeadersVisible = false;
      this.dgvResult.Size = new System.Drawing.Size(720, 554);

      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(1020, 620);
      this.Controls.Add(this.tabsMain);
      this.Controls.Add(this.pnlSidebar);
      this.Controls.Add(this.menuBar);
      this.MainMenuStrip = this.menuBar;
      this.MinimumSize = new System.Drawing.Size(800, 500);
      this.Name = "Form1";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Решение СЛАУ (A·X + B = 0)";
      this.menuBar.ResumeLayout(false);
      this.menuBar.PerformLayout();
      this.pnlSidebar.ResumeLayout(false);
      this.pnlSidebar.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numDimension)).EndInit();
      this.tabsMain.ResumeLayout(false);
      this.tabInput.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).EndInit();
      this.tabResult.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
      this.ResumeLayout(false);
      this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.MenuStrip menuBar;
    private System.Windows.Forms.ToolStripMenuItem miFile;
    private System.Windows.Forms.ToolStripMenuItem miImportFile;
    private System.Windows.Forms.ToolStripMenuItem miImportGoogle;
    private System.Windows.Forms.ToolStripMenuItem miExportCsv;
    private System.Windows.Forms.ToolStripMenuItem miQuit;
    private System.Windows.Forms.ToolStripMenuItem miActions;
    private System.Windows.Forms.ToolStripMenuItem miSolve;
    private System.Windows.Forms.ToolStripMenuItem miRandomize;
    private System.Windows.Forms.ToolStripMenuItem miReset;
    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Label lblFormulaInfo;
    private System.Windows.Forms.Label lblSize;
    private System.Windows.Forms.NumericUpDown numDimension;
    private System.Windows.Forms.Label lblMethods;
    private System.Windows.Forms.CheckedListBox clbMethods;
    private System.Windows.Forms.Label lblTimings;
    private System.Windows.Forms.ListView lvTimings;
    private System.Windows.Forms.ColumnHeader colMethod;
    private System.Windows.Forms.ColumnHeader colMs;
    private System.Windows.Forms.TabControl tabsMain;
    private System.Windows.Forms.TabPage tabInput;
    private System.Windows.Forms.DataGridView dgvInput;
    private System.Windows.Forms.TabPage tabResult;
    private System.Windows.Forms.DataGridView dgvResult;
  }
}

