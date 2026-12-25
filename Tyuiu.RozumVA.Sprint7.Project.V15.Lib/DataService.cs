using System.Globalization;
using System.Text;

namespace Tyuiu.RozumVA.Sprint7.Project.V15.Lib
{
    public class DataService
    {
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

        // ---------- ДОГОВОРЫ ----------
        public List<ContractRecord> LoadContracts(string path)
        {
            var result = new List<ContractRecord>();
            var lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var parts = lines[i].Split(';');
                if (parts.Length < 7) continue;

                if (i == 0 && parts[0].Trim().Equals("Code", StringComparison.OrdinalIgnoreCase))
                    continue;

                result.Add(new ContractRecord
                {
                    Code = parts[0].Trim(),
                    Organization = parts[1].Trim(),
                    ContractType = parts[2].Trim(),
                    StartDate = DateTime.ParseExact(parts[3].Trim(), "yyyy-MM-dd", Inv),
                    EndDate = DateTime.ParseExact(parts[4].Trim(), "yyyy-MM-dd", Inv),
                    Amount = decimal.Parse(parts[5].Trim().Replace(',', '.'), Inv),
                    Notes = parts[6].Trim()
                });
            }

            return result;
        }

        public void SaveContracts(string path, IEnumerable<ContractRecord> contracts)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Code;Organization;ContractType;StartDate;EndDate;Amount;Notes");
            foreach (var c in contracts)
            {
                sb.AppendLine(string.Join(';',
                    c.Code,
                    c.Organization,
                    c.ContractType,
                    c.StartDate.ToString("yyyy-MM-dd", Inv),
                    c.EndDate.ToString("yyyy-MM-dd", Inv),
                    c.Amount.ToString(Inv),
                    c.Notes));
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        // ---------- СОТРУДНИКИ ----------
        public List<EmployeeRecord> LoadEmployees(string path)
        {
            var result = new List<EmployeeRecord>();
            var lines = File.ReadAllLines(path, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var parts = lines[i].Split(';');
                if (parts.Length < 8) continue;

                if (i == 0 && parts[0].Trim().Equals("Number", StringComparison.OrdinalIgnoreCase))
                    continue;

                result.Add(new EmployeeRecord
                {
                    Number = int.Parse(parts[0].Trim(), Inv),
                    FullName = parts[1].Trim(),
                    Address = parts[2].Trim(),
                    Phone = parts[3].Trim(),
                    Position = parts[4].Trim(),
                    Salary = decimal.Parse(parts[5].Trim().Replace(',', '.'), Inv),
                    ContractCode = parts[6].Trim(),
                    WorkPeriod = parts[7].Trim()
                });
            }

            return result;
        }

        public void SaveEmployees(string path, IEnumerable<EmployeeRecord> employees)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Number;FullName;Address;Phone;Position;Salary;ContractCode;WorkPeriod");
            foreach (var e in employees)
            {
                sb.AppendLine(string.Join(';',
                    e.Number,
                    e.FullName,
                    e.Address,
                    e.Phone,
                    e.Position,
                    e.Salary.ToString(Inv),
                    e.ContractCode,
                    e.WorkPeriod));
            }
            File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
        }

        // ---------- ПОИСК, ФИЛЬТРАЦИЯ, СОРТИРОВКА ----------
        public List<ContractRecord> SearchContracts(IEnumerable<ContractRecord> contracts, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return contracts.ToList();

            string q = query.Trim();
            return contracts.Where(c =>
                c.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.Organization.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.ContractType.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                c.Notes.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<ContractRecord> FilterByType(IEnumerable<ContractRecord> contracts, string type)
        {
            if (string.IsNullOrWhiteSpace(type) || type == "Все")
                return contracts.ToList();

            return contracts.Where(c =>
                c.ContractType.Equals(type, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<ContractRecord> SortContracts(IEnumerable<ContractRecord> contracts, string sortBy, bool ascending = true)
        {
            IOrderedEnumerable<ContractRecord> ordered = sortBy switch
            {
                "Сумма" => ascending ? contracts.OrderBy(c => c.Amount) : contracts.OrderByDescending(c => c.Amount),
                "Организация" => ascending ? contracts.OrderBy(c => c.Organization) : contracts.OrderByDescending(c => c.Organization),
                "Дата начала" => ascending ? contracts.OrderBy(c => c.StartDate) : contracts.OrderByDescending(c => c.StartDate),
                "Дата окончания" => ascending ? contracts.OrderBy(c => c.EndDate) : contracts.OrderByDescending(c => c.EndDate),
                _ => ascending ? contracts.OrderBy(c => c.Code) : contracts.OrderByDescending(c => c.Code)
            };
            return ordered.ToList();
        }

        // ---------- СТАТИСТИКА ----------
        public ContractStatistics CalculateStatistics(IEnumerable<ContractRecord> contracts)
        {
            var list = contracts.ToList();
            if (list.Count == 0)
            {
                return new ContractStatistics();
            }

            return new ContractStatistics
            {
                Count = list.Count,
                Sum = list.Sum(c => c.Amount),
                Average = Math.Round(list.Average(c => c.Amount), 2),
                Min = list.Min(c => c.Amount),
                Max = list.Max(c => c.Amount)
            };
        }

        public Dictionary<string, decimal> GetSumByType(IEnumerable<ContractRecord> contracts)
        {
            return contracts
                .GroupBy(c => string.IsNullOrWhiteSpace(c.ContractType) ? "Без вида" : c.ContractType)
                .ToDictionary(g => g.Key, g => g.Sum(c => c.Amount));
        }
    }
}
