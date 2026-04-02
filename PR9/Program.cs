using System;
using System.Collections.Generic;
using System.Linq;

public class RoomBookingSystem
{
    public void BookRoom(string type) => Console.WriteLine($"Номер ({type}) забронирован.");
    public void Cancel() => Console.WriteLine("Бронирование номера отменено.");
}

public class RestaurantSystem
{
    public void ReserveTable() => Console.WriteLine("Стол в ресторане забронирован.");
    public void OrderFood(string dish) => Console.WriteLine($"Заказано блюдо: {dish}");
    public void OrderTaxi() => Console.WriteLine("Такси вызвано к входу отеля.");
}

public class EventManagementSystem
{
    public void BookHall() => Console.WriteLine("Конференц-зал забронирован.");
    public void OrderEquipment(string equipment) => Console.WriteLine($"Заказано оборудование: {equipment}");
}

public class CleaningService
{
    public void ScheduleCleaning(string room) => Console.WriteLine($"Уборка номера {room} запланирована.");
    public void CleanNow() => Console.WriteLine("Выполняется уборка по запросу.");
}

public class HotelFacade
{
    private RoomBookingSystem _rooms = new RoomBookingSystem();
    private RestaurantSystem _restaurant = new RestaurantSystem();
    private EventManagementSystem _events = new EventManagementSystem();
    private CleaningService _cleaning = new CleaningService();

    public void BookRoomWithService(string type, string food)
    {
        _rooms.BookRoom(type);
        _restaurant.OrderFood(food);
        _cleaning.ScheduleCleaning("101");
    }

    public void OrganizeEvent(string equipment, int participantRooms)
    {
        _events.BookHall();
        _events.OrderEquipment(equipment);
        for (int i = 0; i < participantRooms; i++) _rooms.BookRoom("Standard");
    }

    public void ReserveTableWithTaxi()
    {
        _restaurant.ReserveTable();
        _restaurant.OrderTaxi();
    }

    public void RequestEmergencyCleaning() => _cleaning.CleanNow();
    public void CancelAllBookings() => _rooms.Cancel();
}

public abstract class OrganizationComponent
{
    public string Name { get; protected set; } = string.Empty;
    public abstract void Display(int depth = 0);
    public abstract decimal GetBudget();
    public abstract int GetEmployeeCount();
    public abstract void ListAllEmployees();
}

public class Employee : OrganizationComponent
{
    public string Position { get; set; }
    public decimal Salary { get; set; }
    public bool IsContractor { get; set; }

    public Employee(string name, string position, decimal salary, bool isContractor = false)
    {
        Name = name;
        Position = position;
        Salary = salary;
        IsContractor = isContractor;
    }

    public override void Display(int depth = 0)
    {
        string type = IsContractor ? "[Контрактор]" : "[Штат]";
        Console.WriteLine($"{new string(' ', depth * 2)} - {Name} ({Position}), З/П: {Salary} {type}");
    }

    public override decimal GetBudget() => IsContractor ? 0 : Salary;
    public override int GetEmployeeCount() => 1;
    public override void ListAllEmployees() => Console.WriteLine($"{Name} - {Position}");
}

public class Department : OrganizationComponent
{
    private List<OrganizationComponent> _children = new List<OrganizationComponent>();

    public Department(string name) => Name = name;

    public void Add(OrganizationComponent? component)
    {
        if (component != null && !_children.Contains(component)) _children.Add(component);
    }

    public void Remove(OrganizationComponent? component)
    {
        if (component != null) _children.Remove(component);
    }

    public override void Display(int depth = 0)
    {
        Console.WriteLine($"{new string(' ', depth * 2)} + Отдел: {Name}");
        foreach (var child in _children) child.Display(depth + 1);
    }

    public override decimal GetBudget() => _children.Sum(c => c.GetBudget());
    public override int GetEmployeeCount() => _children.Sum(c => c.GetEmployeeCount());

    public override void ListAllEmployees()
    {
        foreach (var child in _children) child.ListAllEmployees();
    }

    public Employee? FindEmployee(string name)
    {
        foreach (var child in _children)
        {
            if (child is Employee e && e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return e;
            if (child is Department d)
            {
                var found = d.FindEmployee(name);
                if (found != null) return found;
            }
        }
        return null;
    }
}

class Program
{
    static void Main()
    {
        HotelFacade hotel = new HotelFacade();
        hotel.BookRoomWithService("Люкс", "Паста");
        hotel.OrganizeEvent("Проектор", 2);
        hotel.ReserveTableWithTaxi();
        hotel.RequestEmergencyCleaning();

        Department company = new Department("Главный офис");
        Department itDept = new Department("IT Отдел");

        Employee ceo = new Employee("Алексей", "CEO", 10000);
        Employee dev = new Employee("Дмитрий", "Разработчик", 5000);
        Employee freelancer = new Employee("Игорь", "Дизайнер", 2000, true);

        company.Add(ceo);
        company.Add(itDept);
        itDept.Add(dev);
        itDept.Add(freelancer);

        company.Display();

        var found = company.FindEmployee("Дмитрий");
        if (found != null)
        {
            found.Salary = 5500;
        }

        itDept.ListAllEmployees();
    }
}