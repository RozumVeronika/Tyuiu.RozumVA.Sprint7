namespace Tyuiu.RozumVA.Sprint7.Project.V15.Lib
{
    public class ContractRecord
    {
        public string Code { get; set; } = string.Empty;          // Шифр договора
        public string Organization { get; set; } = string.Empty;  // Наименование организации
        public string ContractType { get; set; } = string.Empty;  // Вид договора
        public DateTime StartDate { get; set; }                   // Дата начала
        public DateTime EndDate { get; set; }                     // Дата окончания
        public decimal Amount { get; set; }                       // Сумма договора
        public string Notes { get; set; } = string.Empty;         // Примечание
    }
}