namespace Tyuiu.RozumVA.Sprint7.Project.V15
{
    public class FormAbout_RVA : Form
    {
        public FormAbout_RVA()
        {
            Name = "formAbout_RVA";
            Text = "О программе — Договорная деятельность";
            Size = new Size(460, 260);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var labelTitle_RVA = new Label
            {
                Name = "labelAboutTitle_RVA",
                Text = "АИС «Договорная деятельность организации»",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var labelBody_RVA = new Label
            {
                Name = "labelAboutBody_RVA",
                Text = "Спринт 7 | Вариант 15 (Project.V15)\n" +
                       "Выполнила: Розум В.А.\n\n" +
                       "Приложение предназначено для учёта договоров и сотрудников,\n" +
                       "хранения данных в формате CSV, поиска, фильтрации,\n" +
                       "сортировки, расчёта статистики и построения гистограммы.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.5f)
            };

            var buttonClose_RVA = new Button
            {
                Name = "buttonCloseAbout_RVA",
                Text = "Закрыть",
                Dock = DockStyle.Bottom,
                Height = 36
            };
            buttonClose_RVA.Click += (_, _) => Close();

            Controls.Add(labelBody_RVA);
            Controls.Add(labelTitle_RVA);
            Controls.Add(buttonClose_RVA);
        }
    }
}