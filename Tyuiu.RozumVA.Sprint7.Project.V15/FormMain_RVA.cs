using System.ComponentModel;
using Tyuiu.RozumVA.Sprint7.Project.V15.Lib;

namespace Tyuiu.RozumVA.Sprint7.Project.V15
{
    public class FormMain_RVA : Form
    {
        private readonly DataService dataService_RVA = new();
        private List<ContractRecord> allContracts_RVA = new();
        private BindingList<ContractRecord> viewContracts_RVA = new();
        private BindingList<EmployeeRecord> employees_RVA = new();

        private readonly ToolTip toolTip_RVA = new();
        private TabControl tabControlMain_RVA = null!;
        private DataGridView dataGridViewContracts_RVA = null!;
        private DataGridView dataGridViewEmployees_RVA = null!;
        private TextBox textBoxSearch_RVA = null!;
        private ComboBox comboBoxFilterType_RVA = null!;
        private ComboBox comboBoxSort_RVA = null!;
        private CheckBox checkBoxAscending_RVA = null!;
        private Label labelStats_RVA = null!;
        private Panel panelChart_RVA = null!;

        public FormMain_RVA()
        {
            Name = "formMain_RVA";
            Text = "Договорная деятельность организации — Розум В.А. | Спринт 7 | Вариант 15";
            Size = new Size(1100, 680);
            MinimumSize = new Size(860, 520);
            StartPosition = FormStartPosition.CenterScreen;

            BuildUi_RVA();
            LoadDemoData_RVA();
            ApplyFiltersAndStats_RVA();
        }

        private void BuildUi_RVA()
        {
            var menuStripMain_RVA = new MenuStrip { Name = "menuStripMain_RVA" };
            var menuFile_RVA = new ToolStripMenuItem("Файл") { Name = "menuItemFile_RVA" };
            menuFile_RVA.DropDownItems.Add("Открыть договоры (CSV)…", null, (_, _) => OpenContractsCsv_RVA());
            menuFile_RVA.DropDownItems.Add("Сохранить договоры (CSV)…", null, (_, _) => SaveContractsCsv_RVA());
            menuFile_RVA.DropDownItems.Add(new ToolStripSeparator());
            menuFile_RVA.DropDownItems.Add("Открыть сотрудников (CSV)…", null, (_, _) => OpenEmployeesCsv_RVA());
            menuFile_RVA.DropDownItems.Add("Сохранить сотрудников (CSV)…", null, (_, _) => SaveEmployeesCsv_RVA());
            menuFile_RVA.DropDownItems.Add(new ToolStripSeparator());
            menuFile_RVA.DropDownItems.Add("Выход", null, (_, _) => Close());

            var menuHelp_RVA = new ToolStripMenuItem("Справка") { Name = "menuItemHelp_RVA" };
            menuHelp_RVA.DropDownItems.Add("Руководство пользователя", null, (_, _) => new FormHelp_RVA().ShowDialog(this));
            menuHelp_RVA.DropDownItems.Add("О программе", null, (_, _) => new FormAbout_RVA().ShowDialog(this));

            menuStripMain_RVA.Items.Add(menuFile_RVA);
            menuStripMain_RVA.Items.Add(menuHelp_RVA);
            MainMenuStrip = menuStripMain_RVA;

            var toolStripMain_RVA = new ToolStrip { Name = "toolStripMain_RVA", GripStyle = ToolStripGripStyle.Hidden };
            var btnOpen_RVA = new ToolStripButton("Открыть CSV") { Name = "toolButtonOpenCsv_RVA", ToolTipText = "Загрузить договоры из CSV" };
            btnOpen_RVA.Click += (_, _) => OpenContractsCsv_RVA();
            var btnSave_RVA = new ToolStripButton("Сохранить CSV") { Name = "toolButtonSaveCsv_RVA", ToolTipText = "Сохранить договоры в CSV" };
            btnSave_RVA.Click += (_, _) => SaveContractsCsv_RVA();
            var btnAdd_RVA = new ToolStripButton("Добавить") { Name = "toolButtonAddRow_RVA", ToolTipText = "Добавить новую строку договора" };
            btnAdd_RVA.Click += (_, _) => AddContractRow_RVA();
            var btnDel_RVA = new ToolStripButton("Удалить") { Name = "toolButtonDeleteRow_RVA", ToolTipText = "Удалить выделенный договор" };
            btnDel_RVA.Click += (_, _) => DeleteContractRow_RVA();
            var btnHelp_RVA = new ToolStripButton("Справка") { Name = "toolButtonHelp_RVA", ToolTipText = "Открыть руководство пользователя" };
            btnHelp_RVA.Click += (_, _) => new FormHelp_RVA().ShowDialog(this);
            var btnAbout_RVA = new ToolStripButton("О программе") { Name = "toolButtonAbout_RVA", ToolTipText = "Сведения ограмме" };
            btnAbout_RVA.Click += (_, _) => new FormAbout_RVA().ShowDialog(this);

            toolStripMain_RVA.Items.AddRange(new ToolStripItem[]
            {
                btnOpen_RVA, btnSave_RVA, new ToolStripSeparator(),
                btnAdd_RVA, btnDel_RVA, new ToolStripSeparator(),
                btnHelp_RVA, btnAbout_RVA
            });

            var panelFilter_RVA = new FlowLayoutPanel
            {
                Name = "panelFilter_RVA",
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(8, 8, 8, 4),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            var lblSearch_RVA = new Label { Name = "labelSearch_RVA", Text = "Поиск:", AutoSize = true, Margin = new Padding(0, 5, 4, 0) };
            textBoxSearch_RVA = new TextBox { Name = "textBoxSearch_RVA", Width = 200 };
            textBoxSearch_RVA.TextChanged += (_, _) => ApplyFiltersAndStats_RVA();
            toolTip_RVA.SetToolTip(textBoxSearch_RVA, "Поиск по шифру, организации, виду или примечанию");

            var lblFilter_RVA = new Label { Name = "labelFilterType_RVA", Text = "Вид:", AutoSize = true, Margin = new Padding(12, 5, 4, 0) };
            comboBoxFilterType_RVA = new ComboBox { Name = "comboBoxFilterType_RVA", DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
            comboBoxFilterType_RVA.Items.AddRange(new object[] { "Все", "Поставка", "Услуги", "Подряд", "Аренда" });
            comboBoxFilterType_RVA.SelectedIndex = 0;
            comboBoxFilterType_RVA.SelectedIndexChanged += (_, _) => ApplyFiltersAndStats_RVA();

            var lblSort_RVA = new Label { Name = "labelSort_RVA", Text = "Сортировка:", AutoSize = true, Margin = new Padding(12, 5, 4, 0) };
            comboBoxSort_RVA = new ComboBox { Name = "comboBoxSort_RVA", DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
            comboBoxSort_RVA.Items.AddRange(new object[] { "Шифр", "Организация", "Сумма", "Дата начала", "Дата окончания" });
            comboBoxSort_RVA.SelectedIndex = 0;
            comboBoxSort_RVA.SelectedIndexChanged += (_, _) => ApplyFiltersAndStats_RVA();

            checkBoxAscending_RVA = new CheckBox { Name = "checkBoxAscending_RVA", Text = "По возрастанию", Checked = true, AutoSize = true, Margin = new Padding(10, 4, 0, 0) };
            checkBoxAscending_RVA.CheckedChanged += (_, _) => ApplyFiltersAndStats_RVA();

            panelFilter_RVA.Controls.AddRange(new Control[]
            {
                lblSearch_RVA, textBoxSearch_RVA,
                lblFilter_RVA, comboBoxFilterType_RVA,
                lblSort_RVA, comboBoxSort_RVA,
                checkBoxAscending_RVA
            });

            tabControlMain_RVA = new TabControl { Name = "tabControlMain_RVA", Dock = DockStyle.Fill };

            var tabContracts_RVA = new TabPage("Договоры") { Name = "tabPageContracts_RVA" };
            dataGridViewContracts_RVA = new DataGridView
            {
                Name = "dataGridViewContracts_RVA",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dataGridViewContracts_RVA.CellValueChanged += (_, _) => UpdateStatsAndChart_RVA();
            tabContracts_RVA.Controls.Add(dataGridViewContracts_RVA);

            var tabEmployees_RVA = new TabPage("Сотрудники") { Name = "tabPageEmployees_RVA" };
            dataGridViewEmployees_RVA = new DataGridView
            {
                Name = "dataGridViewEmployees_RVA",
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DataSource = employees_RVA
            };
            tabEmployees_RVA.Controls.Add(dataGridViewEmployees_RVA);

            var tabChart_RVA = new TabPage("График (гистограмма)") { Name = "tabPageChart_RVA" };
            panelChart_RVA = new Panel { Name = "panelChart_RVA", Dock = DockStyle.Fill, BackColor = Color.White };
            panelChart_RVA.Paint += PanelChart_Paint_RVA;
            panelChart_RVA.Resize += (_, _) => panelChart_RVA.Invalidate();
            tabChart_RVA.Controls.Add(panelChart_RVA);

            tabControlMain_RVA.TabPages.AddRange(new[] { tabContracts_RVA, tabEmployees_RVA, tabChart_RVA });

            labelStats_RVA = new Label
            {
                Name = "labelStatistics_RVA",
                Dock = DockStyle.Bottom,
                Height = 32,
                Padding = new Padding(10, 0, 10, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.FromArgb(240, 244, 248),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            Controls.Add(tabControlMain_RVA);
            Controls.Add(panelFilter_RVA);
            Controls.Add(labelStats_RVA);
            Controls.Add(toolStripMain_RVA);
            Controls.Add(menuStripMain_RVA);
        }

        private void LoadDemoData_RVA()
        {
            allContracts_RVA = new List<ContractRecord>
            {
                new() { Code = "Д-001", Organization = "ООО Альфа", ContractType = "Поставка", StartDate = new DateTime(2026, 1, 10), EndDate = new DateTime(2026, 6, 30), Amount = 150000m, Notes = "Оборудование" },
                new() { Code = "Д-002", Organization = "АО Бета", ContractType = "Услуги", StartDate = new DateTime(2026, 2, 1), EndDate = new DateTime(2026, 12, 31), Amount = 240000m, Notes = "ИТ-сопровождение" },
                new() { Code = "Д-003", Organization = "ООО Гамма", ContractType = "Подряд", StartDate = new DateTime(2026, 3, 15), EndDate = new DateTime(2026, 10, 15), Amount = 380000m, Notes = "Ремонт" },
                new() { Code = "Д-004", Organization = "ИП Сидоров", ContractType = "Аренда", StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31), Amount = 120000m, Notes = "Склад" },
                new() { Code = "Д-005", Organization = "ООО Дельта", ContractType = "Поставка", StartDate = new DateTime(2026, 4, 5), EndDate = new DateTime(2026, 9, 5), Amount = 210000m, Notes = "Материалы" }
            };

            employees_RVA = new BindingList<EmployeeRecord>
            {
                new() { Number = 1, FullName = "Иванов Иван Иванович", Address = "г. Тюмень, ул. Ленина, 10", Phone = "+7-900-111-22-33", Position = "Менеджер", Salary = 65000m, ContractCode = "Д-001", WorkPeriod = "01.2026–06.2026" },
                new() { Number = 2, FullName = "Петрова Анна Сергеевна", Address = "г. Тюмень, ул. Республики, 50", Phone = "+7-900-222-33-44", Position = "Юрист", Salary = 78000m, ContractCode = "Д-002", WorkPeriod = "02.2026–12.2026" }
            };
            dataGridViewEmployees_RVA.DataSource = employees_RVA;
        }

        private void ApplyFiltersAndStats_RVA()
        {
            var filtered = dataService_RVA.SearchContracts(allContracts_RVA, textBoxSearch_RVA.Text);
            string type = comboBoxFilterType_RVA.SelectedItem?.ToString() ?? "Все";
            filtered = dataService_RVA.FilterByType(filtered, type);
            string sortBy = comboBoxSort_RVA.SelectedItem?.ToString() ?? "Шифр";
            filtered = dataService_RVA.SortContracts(filtered, sortBy, checkBoxAscending_RVA.Checked);

            viewContracts_RVA = new BindingList<ContractRecord>(filtered);
            dataGridViewContracts_RVA.DataSource = viewContracts_RVA;
            UpdateStatsAndChart_RVA();
        }

        private void UpdateStatsAndChart_RVA()
        {
            var stats = dataService_RVA.CalculateStatistics(viewContracts_RVA);
            labelStats_RVA.Text =
                $"Количество: {stats.Count}   |   Сумма: {stats.Sum:N2} ₽   |   " +
                $"Среднее: {stats.Average:N2} ₽   |   Min: {stats.Min:N2} ₽   |   Max: {stats.Max:N2} ₽";
            panelChart_RVA.Invalidate();
        }

        private void AddContractRow_RVA()
        {
            var item = new ContractRecord
            {
                Code = $"Д-{allContracts_RVA.Count + 1:000}",
                Organization = "Новая организация",
                ContractType = "Поставка",
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddMonths(3),
                Amount = 50000m,
                Notes = ""
            };
            allContracts_RVA.Add(item);
            ApplyFiltersAndStats_RVA();
        }

        private void DeleteContractRow_RVA()
        {
            if (dataGridViewContracts_RVA.CurrentRow?.DataBoundItem is ContractRecord selected)
            {
                allContracts_RVA.Remove(selected);
                ApplyFiltersAndStats_RVA();
            }
        }

        private void OpenContractsCsv_RVA()
        {
            using var dlg = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                allContracts_RVA = dataService_RVA.LoadContracts(dlg.FileName);
                ApplyFiltersAndStats_RVA();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveContractsCsv_RVA()
        {
            using var dlg = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "contracts.csv" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                dataService_RVA.SaveContracts(dlg.FileName, allContracts_RVA);
                MessageBox.Show("Договоры сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenEmployeesCsv_RVA()
        {
            using var dlg = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                var list = dataService_RVA.LoadEmployees(dlg.FileName);
                employees_RVA = new BindingList<EmployeeRecord>(list);
                dataGridViewEmployees_RVA.DataSource = employees_RVA;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла сотрудников:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveEmployeesCsv_RVA()
        {
            using var dlg = new SaveFileDialog { Filter = "CSV файлы (*.csv)|*.csv", FileName = "employees.csv" };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                dataService_RVA.SaveEmployees(dlg.FileName, employees_RVA);
                MessageBox.Show("Сотрудники сохранены.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PanelChart_Paint_RVA(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(Color.White);

            var byType = dataService_RVA.GetSumByType(viewContracts_RVA);
            if (byType.Count == 0)
            {
                g.DrawString("Нет данных для построения графика", new Font("Segoe UI", 12), Brushes.Gray, 20, 20);
                return;
            }

            int marginLeft = 70;
            int marginBottom = 55;
            int marginTop = 45;
            int marginRight = 30;

            int chartW = panelChart_RVA.Width - marginLeft - marginRight;
            int chartH = panelChart_RVA.Height - marginTop - marginBottom;
            if (chartW <= 50 || chartH <= 50) return;

            decimal maxVal = Math.Max(1m, byType.Values.Max());
            using var titleFont = new Font("Segoe UI", 12, FontStyle.Bold);
            g.DrawString("Сумма договоров по видам", titleFont, Brushes.Black, marginLeft, 12);

            g.DrawLine(Pens.Black, marginLeft, marginTop, marginLeft, marginTop + chartH);
            g.DrawLine(Pens.Black, marginLeft, marginTop + chartH, marginLeft + chartW, marginTop + chartH);

            int count = byType.Count;
            int slotW = chartW / count;
            int barW = Math.Max(24, (int)(slotW * 0.55));
            Color[] colors = { Color.SteelBlue, Color.SeaGreen, Color.DarkOrange, Color.MediumPurple, Color.IndianRed };

            int i = 0;
            using var labelFont = new Font("Segoe UI", 9);
            foreach (var kv in byType)
            {
                double ratio = (double)(kv.Value / maxVal);
                int barH = (int)(ratio * (chartH - 10));
                int x = marginLeft + i * slotW + (slotW - barW) / 2;
                int y = marginTop + chartH - barH;

                using var brush = new SolidBrush(colors[i % colors.Length]);
                g.FillRectangle(brush, x, y, barW, barH);
                g.DrawRectangle(Pens.DimGray, x, y, barW, barH);

                string valText = $"{kv.Value:N0}";
                var valSize = g.MeasureString(valText, labelFont);
                g.DrawString(valText, labelFont, Brushes.Black, x + (barW - valSize.Width) / 2, y - 18);

                var keySize = g.MeasureString(kv.Key, labelFont);
                g.DrawString(kv.Key, labelFont, Brushes.Black, x + (barW - keySize.Width) / 2, marginTop + chartH + 8);
                i++;
            }
        }
    }
}