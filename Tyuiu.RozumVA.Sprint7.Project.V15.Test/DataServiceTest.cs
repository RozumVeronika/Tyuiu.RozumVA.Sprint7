using System.Text;
using Tyuiu.RozumVA.Sprint7.Project.V15.Lib;

namespace Tyuiu.RozumVA.Sprint7.Project.V15.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckSaveAndLoadContractsCsv()
        {
            var ds = new DataService();
            string path = Path.Combine(Path.GetTempPath(), $"contracts_{Guid.NewGuid():N}.csv");

            try
            {
                var source = new List<ContractRecord>
                {
                    new()
                    {
                        Code = "Д-001",
                        Organization = "ООО Альфа",
                        ContractType = "Поставка",
                        StartDate = new DateTime(2026, 1, 10),
                        EndDate = new DateTime(2026, 6, 30),
                        Amount = 150000m,
                        Notes = "Тест"
                    }
                };

                ds.SaveContracts(path, source);
                var loaded = ds.LoadContracts(path);

                Assert.AreEqual(1, loaded.Count);
                Assert.AreEqual("Д-001", loaded[0].Code);
                Assert.AreEqual(150000m, loaded[0].Amount);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        [TestMethod]
        public void CheckSearchFilterSortAndStatistics()
        {
            var ds = new DataService();
            var list = new List<ContractRecord>
            {
                new() { Code = "Д-002", Organization = "АО Бета", ContractType = "Услуги", Amount = 200m },
                new() { Code = "Д-001", Organization = "ООО Альфа", ContractType = "Поставка", Amount = 100m },
                new() { Code = "Д-003", Organization = "ООО Гамма", ContractType = "Поставка", Amount = 300m }
            };

            var found = ds.SearchContracts(list, "Альфа");
            Assert.AreEqual(1, found.Count);

            var filtered = ds.FilterByType(list, "Поставка");
            Assert.AreEqual(2, filtered.Count);

            var sorted = ds.SortContracts(list, "Сумма", ascending: true);
            Assert.AreEqual("Д-001", sorted[0].Code);

            var stats = ds.CalculateStatistics(list);
            Assert.AreEqual(3, stats.Count);
            Assert.AreEqual(600m, stats.Sum);
            Assert.AreEqual(200m, stats.Average);
            Assert.AreEqual(100m, stats.Min);
            Assert.AreEqual(300m, stats.Max);

            var byType = ds.GetSumByType(list);
            Assert.AreEqual(400m, byType["Поставка"]);
        }
    }
}