using System;
using System.Collections.Generic;
using System.Text;

namespace GenericSpecifications
{
    public class Product
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string Category { get; set; }
    }

    public class LoanApplication
    {
        public string Id { get; set; }
        public int CreditScore { get; set; }
        public decimal MonthlyIncome { get; set; }
        public bool IsEmployed { get; set; }
        public bool HasCollateral { get; set; }
        public bool HasBankruptcy { get; set; }
    }

    public class Candidate
    {
        public string Id { get; set; }
        public int ExperienceYears { get; set; }
        public decimal SalaryExpectation { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public bool IsRemote { get; set; }
    }

    public class ShipmentOrder
    {
        public string Id { get; set; }
        public double WeightKg { get; set; }
        public bool IsFragile { get; set; }
        public bool IsExpress { get; set; }
        public string Zone { get; set; }
    }

    public static class SpecificationDemo
    {
        public static void Run()
        {
            // 1. PRODUCT FILTERING DEMO
            Console.WriteLine("E-commerce product filtering");

            var products = new List<Product>
            {
                new Product { Name = "Keyboard", Price = 80m, Stock = 3, Category = "Electronics" },
                new Product { Name = "Monitor", Price = 95m, Stock = 8, Category = "Electronics" },
                new Product { Name = "Mouse", Price = 25m, Stock = 0, Category = "Electronics" },
                new Product { Name = "Laptop", Price = 1200m, Stock = 5, Category = "Electronics" },
                new Product { Name = "Desk", Price = 150m, Stock = 10, Category = "Furniture" }
            };

            var inStock = Specification.Create<Product>(p => p.Stock > 0);
            var outOfStock = Specification.Create<Product>(p => p.Stock == 0);
            var electronics = Specification.Create<Product>(p => p.Category == "Electronics");
            var affordable = new InRangeSpecification<Product, decimal>(p => p.Price, 0m, 100m);
            var premiumPrice = Specification.Create<Product>(p => p.Price >= 500m);

            var promoEligible = Specification.AllOf(inStock, electronics, affordable);
            var restock = outOfStock.And(electronics);
            var premiumElectronics = electronics.And(premiumPrice);

            Console.WriteLine("Promo eligible:");
            foreach (var p in products.Where(promoEligible))
            {
                Console.WriteLine($"  {p.Name} (${p.Price}, stock={p.Stock})");
            }

            Console.WriteLine("Restock candidates:");
            foreach (var p in products.Where(restock))
            {
                Console.WriteLine($"  {p.Name} (stock={p.Stock})");
            }

            var firstPremium = products.FirstOrDefault(premiumElectronics);
            Console.WriteLine("Premium electronics (first match):");
            if (firstPremium != null)
            {
                Console.WriteLine($"  {firstPremium.Name} (${firstPremium.Price})");
            }

            int affordableCount = products.Count(electronics.And(affordable));
            Console.WriteLine($"Affordable electronics count: {affordableCount}");
            Console.WriteLine();

            // 2. LOAN APPROVAL DEMO
            Console.WriteLine("Loan approval rules");

            var loans = new List<LoanApplication>
            {
                new LoanApplication { Id = "A-01", CreditScore = 720, MonthlyIncome = 4200, IsEmployed = true, HasCollateral = false, HasBankruptcy = false },
                new LoanApplication { Id = "A-02", CreditScore = 680, MonthlyIncome = 2800, IsEmployed = false, HasCollateral = false, HasBankruptcy = false },
                new LoanApplication { Id = "A-03", CreditScore = 590, MonthlyIncome = 3100, IsEmployed = true, HasCollateral = false, HasBankruptcy = false },
                new LoanApplication { Id = "A-04", CreditScore = 710, MonthlyIncome = 1900, IsEmployed = true, HasCollateral = false, HasBankruptcy = false },
                new LoanApplication { Id = "A-05", CreditScore = 640, MonthlyIncome = 3500, IsEmployed = true, HasCollateral = false, HasBankruptcy = true },
                new LoanApplication { Id = "A-06", CreditScore = 670, MonthlyIncome = 3400, IsEmployed = true, HasCollateral = true, HasBankruptcy = false }
            };

            var highCredit = Specification.Create<LoanApplication>(l => l.CreditScore >= 700);
            var midCredit = new InRangeSpecification<LoanApplication, int>(l => l.CreditScore, 650, 699);
            var goodIncome = Specification.Create<LoanApplication>(l => l.MonthlyIncome >= 4000);
            var midIncome = new InRangeSpecification<LoanApplication, decimal>(l => l.MonthlyIncome, 3000, 3999);
            var employed = Specification.Create<LoanApplication>(l => l.IsEmployed);
            var collateral = Specification.Create<LoanApplication>(l => l.HasCollateral);
            var noBankruptcy = Specification.Create<LoanApplication>(l => !l.HasBankruptcy);

            var approvedSpec = Specification.AllOf(highCredit, goodIncome, employed, noBankruptcy);
            var manualSpec = noBankruptcy.And(
                Specification.AnyOf(
                    highCredit.And(midIncome).And(employed),
                    midCredit.And(goodIncome).And(employed),
                    midCredit.And(midIncome).And(employed).And(collateral)
                )
            );

            foreach (var l in loans)
            {
                string status = "REJECTED";
                if (approvedSpec.IsSatisfiedBy(l)) status = "APPROVED";
                else if (manualSpec.IsSatisfiedBy(l)) status = "MANUAL REVIEW";

                Console.WriteLine($"{l.Id}: score={l.CreditScore}, income={l.MonthlyIncome} -> {status}");
            }
            Console.WriteLine();

            // 3. JOB SCREENING DEMO
            Console.WriteLine("Job candidate screening");

            var candidates = new List<Candidate>
            {
                new Candidate { Id = "C-01", ExperienceYears = 6, SalaryExpectation = 4500, Skills = new List<string> { "C#", ".NET", "SQL" }, IsRemote = false },
                new Candidate { Id = "C-02", ExperienceYears = 2, SalaryExpectation = 3200, Skills = new List<string> { ".NET" }, IsRemote = true },
                new Candidate { Id = "C-03", ExperienceYears = 5, SalaryExpectation = 5500, Skills = new List<string> { "C#", "Azure" }, IsRemote = true },
                new Candidate { Id = "C-04", ExperienceYears = 8, SalaryExpectation = 3800, Skills = new List<string> { "C#", ".NET", "Docker" }, IsRemote = false }
            };

            var expSpec = new InRangeSpecification<Candidate, int>(c => c.ExperienceYears, 3, 20);
            var salarySpec = new InRangeSpecification<Candidate, decimal>(c => c.SalaryExpectation, 3000, 5000);

            var matchCsharp = new PropertyContainsSpecification<string>(s => s, "C#");
            var matchDotnet = new PropertyContainsSpecification<string>(s => s, ".NET");
            var hasSkills = new HasAnySpecification<Candidate, string>(c => c.Skills, matchCsharp.Or(matchDotnet));

            var shortlist = Specification.AllOf(expSpec, salarySpec, hasSkills);

            var isRemote = Specification.Create<Candidate>(c => c.IsRemote);
            var hasDotnetSkill = new HasAnySpecification<Candidate, string>(c => c.Skills, matchDotnet);
            var backupPool = hasDotnetSkill.And(isRemote).And(shortlist.Not());

            Console.WriteLine("Shortlist:");
            foreach (var c in candidates.Where(shortlist))
            {
                Console.WriteLine($"  {c.Id}: {c.ExperienceYears}y, skills=[{string.Join(", ", c.Skills)}], ask={c.SalaryExpectation}");
            }

            Console.WriteLine("Backup pool:");
            foreach (var c in candidates.Where(backupPool))
            {
                Console.WriteLine($"  {c.Id}: Remote, skills=[{string.Join(", ", c.Skills)}]");
            }
            Console.WriteLine();

            // 4. ORDER ROUTING DEMO
            Console.WriteLine("Order fulfillment routing");

            var orders = new List<ShipmentOrder>
            {
                new ShipmentOrder { Id = "O-100", WeightKg = 1.2, IsFragile = false, IsExpress = false, Zone = "Local" },
                new ShipmentOrder { Id = "O-101", WeightKg = 18.5, IsFragile = false, IsExpress = true, Zone = "Local" },
                new ShipmentOrder { Id = "O-102", WeightKg = 0.8, IsFragile = true, IsExpress = false, Zone = "International" },
                new ShipmentOrder { Id = "O-103", WeightKg = 25.0, IsFragile = true, IsExpress = true, Zone = "International" },
                new ShipmentOrder { Id = "O-104", WeightKg = 4.5, IsFragile = false, IsExpress = false, Zone = "Regional" }
            };

            var airExpressSpec = Specification.Create<ShipmentOrder>(o => o.IsExpress && o.WeightKg <= 5.0 && !o.IsFragile);
            var customSpec = Specification.Create<ShipmentOrder>(o => o.Zone == "International" && o.IsFragile && !o.IsExpress);
            var freightSpec = Specification.Create<ShipmentOrder>(o => o.WeightKg > 15.0 || o.Zone == "International");
            var standardSpec = Specification.Create<ShipmentOrder>(o => true);

            foreach (var o in orders)
            {
                string route;
                if (airExpressSpec.IsSatisfiedBy(o)) route = "AIR-EXPRESS";
                else if (customSpec.IsSatisfiedBy(o)) route = "CUSTOM";
                else if (freightSpec.IsSatisfiedBy(o)) route = "FREIGHT";
                else route = "STANDARD";

                Console.WriteLine($"{o.Id}: {o.WeightKg}kg, fragile={o.IsFragile}, express={o.IsExpress}, zone={o.Zone} -> {route}");
            }
        }
    }
}
