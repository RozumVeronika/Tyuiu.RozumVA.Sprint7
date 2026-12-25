namespace Tyuiu.RozumVA.Sprint7.Project.V15
{
    public class FormHelp_RVA : Form
    {
        public FormHelp_RVA()
        {
            Name = "formHelp_RVA";
            Text = "Руководство пользователя";
            Size = new Size(560, 420);
            StartPosition = FormStartPosition.CenterParent;

            var textBoxGuide_RVA = new TextBox
            {
                Name = "textBoxUserGuide_RVA",
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10),
                Text =
                    "КРАТКОЕ РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ\r\n" +
                    "=================================\r\n\r\n" +
                    "1. Открыть / сохранить CSV:\r\n" +
                    "   Используйте меню «Файл» или кнопки на панели инструментов.\r\n" +
                    "   Разделитель столбцов в CSV — точка с запятой (;), кодировка UTF-8.\r\n\r\n" +
                    "2. Добавление и редактирование:\r\n" +
                    "   • Вкладки «Договоры» и «Сотрудники» позволяют редактировать данные\r\n" +
                    "     прямо в ячейках таблицы.\r\n" +
                    "   • Для добавления строки нажмите «Добавить» (или заполните нижнюю строку).\r\n" +
                    "   • Для удаления выделите строку и нажмите «Удалить».\r\n\r\n" +
                    "3. Поиск, фильтрация и сортировка:\r\n" +
                    "   Введите текст в поле «Поиск», выберите «Вид договора» или способ\r\n" +
                    "   сортировки на панели инструментов.\r\n\r\n" +
                    "4. Статистика и график:\r\n" +
                    "   Внизу отображаются: Количество, Сумма, Среднее, Min, Max.\r\n" +
                    "   На вкладке «График» строится гистограмма сумм по видам договоров."
            };

            var buttonOk_RVA = new Button
            {
                Name = "buttonCloseHelp_RVA",
                Text = "Понятно",
                Dock = DockStyle.Bottom,
                Height = 36
            };
            buttonOk_RVA.Click += (_, _) => Close();

            Controls.Add(textBoxGuide_RVA);
            Controls.Add(buttonOk_RVA);
        }
    }
}