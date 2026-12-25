namespace Tyuiu.RozumVA.Sprint7.Project.V15.Lib
{
    public class EmployeeRecord
    {
        public int Number { get; set; }                           // Номер
        public string FullName { get; set; } = string.Empty;      // ФИО
        public string Address { get; set; } = string.Empty;       // Адрес
        public string Phone { get; set; } = string.Empty;         // Телефон
        public string Position { get; set; } = string.Empty;      // Должность
        public decimal Salary { get; set; }                       // Оклад
        public string ContractCode { get; set; } = string.Empty;  // Шифр договора
        public string WorkPeriod { get; set; } = string.Empty;    // Сроки работы по договору
    }
}