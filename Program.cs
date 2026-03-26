public class Worker
{
    public string FIO { get; set; }
    public decimal Salary { get; set; }

    public Worker(string fio, decimal salary)
    {
        FIO = fio;
        Salary = salary;
    }

    public virtual void Show()
    {
        Console.WriteLine($"Работник: ФИО={FIO}, Зарплата={Salary}");
    }

    public virtual decimal GetSalary()
    {
        return Salary;
    }
}

public class Engineer : Worker
{
    public string Speciality { get; set; }

    public Engineer(string fio, decimal salary, string speciality)
        : base(fio, salary)
    {
        Speciality = speciality;
    }

    public override void Show()
    {
        Console.WriteLine($"Инженер: ФИО={FIO}, Специальность={Speciality}, Зарплата={GetSalary()}");
    }

    public override decimal GetSalary()
    {
        return base.Salary;
    }
}

public class Salesman : Worker
{
    public decimal SalesVolume { get; set; }
    private const decimal Percentage = 0.1m;

    public Salesman(string fio, decimal salary, decimal salesVolume)
        : base(fio, salary)
    {
        SalesVolume = salesVolume;
    }

    public override void Show()
    {
        Console.WriteLine($"Продавец: ФИО={FIO}, Зарплата={GetSalary()}");
    }

    public override decimal GetSalary()
    {
        return base.Salary + (SalesVolume * Percentage);
    }
}

class Program
{
    static void Main()
    {
        Worker worker = new Worker("Иванов И.И.", 50000);
        Engineer engineer = new Engineer("Петров П.П.", 70000, "Программист");
        Salesman salesman = new Salesman("Сидоров С.С.", 40000, 200000);

        Console.WriteLine("Информация о работнике:");
        worker.Show();
        Console.WriteLine();

        Console.WriteLine("Информация об инженере:");
        engineer.Show();
        Console.WriteLine();

        Console.WriteLine("Информация о продавце:");
        salesman.Show();

        Console.ReadKey();
    }
}
