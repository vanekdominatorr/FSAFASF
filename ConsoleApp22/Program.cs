using System;
using System.Collections.Generic;

namespace OrganizationStructure
{
    
    public interface IOrganizationComponent
    {
        decimal GetSalary();
        string Name { get; }
    }

    
    public class Employee : IOrganizationComponent
    {
        public string Name { get; }
        public decimal Salary { get; }

        public Employee(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
        }

        public decimal GetSalary()
        {
            return Salary;
        }
    }

   
    public class Department : IOrganizationComponent
    {
        public string Name { get; }
        private List<IOrganizationComponent> _components = new List<IOrganizationComponent>();

        public Department(string name)
        {
            Name = name;
        }

        public void Add(IOrganizationComponent component)
        {
            _components.Add(component);
        }

        public decimal GetSalary()
        {
            decimal totalSalary = 0;
            foreach (var component in _components)
            {
                totalSalary += component.GetSalary();
            }
            return totalSalary;
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Расчет фонда заработной платы ---");
            Console.WriteLine("Создаем структуру компании...");

            
            Employee developer1 = new Employee("Иван Петров", 150000);
            Employee developer2 = new Employee("Анна Смирнова", 170000);
            Employee manager1 = new Employee("Сергей Иванов", 180000);
            Employee manager2 = new Employee("Ольга Кузнецова", 200000);

            
            Department developmentDepartment = new Department("Отдел Разработки");
            developmentDepartment.Add(developer1);
            developmentDepartment.Add(developer2);

            Department salesDepartment = new Department("Отдел Продаж");
            salesDepartment.Add(manager1);
            salesDepartment.Add(manager2);

            
            Department company = new Department("Компания");
            company.Add(developmentDepartment);
            company.Add(salesDepartment);

            
            Console.WriteLine($"Зарплата программиста '{developer1.Name}': {developer1.GetSalary()}");
            Console.WriteLine($"Общий фонд зарплаты отдела '{developmentDepartment.Name}': {developmentDepartment.GetSalary()}");
            Console.WriteLine($"Общий фонд заработной платы всей компании: {company.GetSalary()}");
        }
    }
}