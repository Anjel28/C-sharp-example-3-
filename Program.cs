//RECURSION EXAMPLES -1.
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

/*class Program
{
    static int Factorial(int n)
    {
        if (n == 0 || n == 1)
        return 1;
        else
        return n * Factorial(n-1);
    }
    static void Main()
    {
        Console.WriteLine("Enter a number");
        int num = Convert.ToInt32(Console.ReadLine());

        int result = Factorial(num);
        Console.WriteLine($"Factorial of {num} is: {result}");
    }
}*/

//2.
/*public class MedicineBox<T>
{
    private  List<T> medicines = new List<T>();

    public void Add(T medicine)
    {
        medicines.Add(medicine);
        Console.WriteLine($"{medicine} added to box.");
    }
}
class Program
{
    static void Main()
    {
        var nameBox = new MedicineBox<string>();
        nameBox.Add("Paracetamol");
        nameBox.Add("Vitamin C");

        var idBox = new MedicineBox<int>();
        idBox.Add(101);
        idBox.Add(202);

    }
}*/

//3.
/*public class Locker<T>
{
    public T item {get; set;}

}
class Program
{
    static void Main()
    {
        var jewelryLocker = new Locker<string> {item = "Gold Necklace"};
        var cashLocker = new Locker<int> {item = 50000};

        Console.WriteLine($"Jewelry: {jewelryLocker.item}");
        Console.WriteLine($"Cash: {cashLocker}");
    }
}*/

//4.
/*public class Bag<T>
{
    private List<T> items = new List<T>();

    public void AddItem(T item)
    {
        items.Add(item);
    }
    public void ShowItems()
    {
        foreach(var item in items)
        {
            Console.WriteLine(item);
        }
    }
}
class Program
{
    static void Main()
    {
        var bookBag = new Bag<string>();
        bookBag.AddItem("Math Book");
        bookBag.AddItem("Science NoteBook ");
        bookBag.ShowItems();

        
    }
}*/

//5. 
/*public class Library<T>
{
    private List<T> items = new List<T>();

    public void AddItem(T item)
    {
        items.Add(item);
        Console.WriteLine($"{item} added to library");
    }
    public void DisplayItems()
    {
        foreach(var item in items)
        {
            Console.WriteLine(item);
        }
    }
}
public class Book
{
    public string Title {get; set;}
    public override string ToString() => $"Book: {Title}";
}
class Program
{
    static void Main()
    {
        Library<Book> bookLibrary = new Library<Book>();
        bookLibrary.AddItem(new Book{ Title = "C# basics"});
        bookLibrary.AddItem(new Book{ Title = "Generics in Depth"});
        bookLibrary.DisplayItems();
    }
}*/

//6.
/*public class Printer
{
    public void Print<T>(T data)
    {
        Console.WriteLine(data);
    }
}
class Program
{
    static void Main()
    {
        Printer P = new Printer();
        P.Print<int>(100);
        P.Print<string>("Hello Generics");
    }
}*/

//6.
/*public interface IRepository<T>
{
    void Add(T item);
    T Get(int id);
}*/
//7.
/*public class Utility
{
    public void PrintData<T>(T Data)
    {
        Console.WriteLine("Data: " + Data);
    }
}
class Program
{
    static void Main()
    {
        Utility util = new Utility();
        util.PrintData<int>(500);
        util.PrintData<string>("Hello!");
    }
}*/

//8.
/*class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        numbers.Add(10);
        numbers.Add(20);

       foreach (int num in numbers)
{
    Console.WriteLine(num);  

List<string> names = new List<string>();
names.Add("Rahul");
names.Add("Priya");

foreach (string name in names)
{
    Console.WriteLine(name);  
}
    }
    }
}*/

//9.
/*class Program
{
    static void Main()
    {
        List<string> students = new List<string>();
       
       students.Add("Rahul");
       students.Add("Priya");
       students.Add("Amit");

       Console.WriteLine("Students List");
       foreach(string student in students)
        {
            Console.WriteLine("student");
        }

        students.Remove("Priya");

        if (students.Contains("Rahul"))
        {
            Console.WriteLine("Rahul in list present");
        }
        Console.WriteLine("All Students: ", +students.Count);
    }
}*/

//List or Array ma difference dijiya
//Array- example
/*class Program
{
    static void Main()
    {
        int[] numbers = new int[3];
        numbers[0] = 10;
        numbers[1] = 20;
        numbers[2] = 30;

        Console.WriteLine("Array elements:");
        foreach(int num in numbers)
        {
            Console.WriteLine(num);
        }
    }
}*/

//List example
/*class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Add(40);

        Console.WriteLine("List elements");

        foreach(int num in numbers)
        {
            Console.WriteLine(num);
        }

        numbers.Remove(20);
        Console.WriteLine("After removing 20:");

        foreach(int num in numbers)
        {
            Console.WriteLine(num);
        }

    }
}*/

//try,catch and finally method questions
/*class Program
{
    static void Main()
    {
        int balance = 5000;

        try
        {
            Console.WriteLine("Enter amount to withdraw");
            int amount = Convert.ToInt32(Console.ReadLine());

            if(amount > balance)
            {
                throw new InvalidOperationException("Insufficient balance!");
            }
            balance -= amount;
            Console.WriteLine("Withdrawl successfull. Remaining bnalance: " +balance);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexcepted errror: ", ex.Message);
        }
        finally
        {
            Console.WriteLine("Transaction process completed.");
        }
    }
}*/

//Dictionary Value Example
//1.
/*class Program
{
    static void Main()
    {
        Dictionary<int, string> students = new Dictionary<int, string>();
        students.Add(101, "Rahul");
        students.Add(102, "Priya");
        students.Add(103, "Amit");
    }
}*/

//INTERFACE EXAMPLES
//1.
/*public interface IVehicle
{
    void Start();
    void Stop();
    void Refuel();
}
public class Car : IVehicle
{
    public void Start()
    {
        Console.WriteLine("Car started with key ignition");
    }
}
class Program
{
    static void Main()
    {
        IVehicle vehicle;

        vehicle = new Car();
        vehicle.Start();
        vehicle.Refuel();
    }
}*/

//2.
/*public interface IPayment
{
    void ProcessPayment(double amount);
}

public class CreditCardPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Paid {amount} using credit card");
    }
}

public class UpiPayment: IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Paid {amount} using UPI.");
    }
}
public class PhnpayPayment: IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Paid {amount} using Phnpay");
    }
}
class Program
{
    static void Main()
    {
        IPayment payment;
        
        payment = new CreditCardPayment();
        payment.ProcessPayment(400);

        payment = new UpiPayment();
        payment.ProcessPayment(200);

        payment = new PhnpayPayment();
        payment.ProcessPayment(500);
    }
}*/

//3.
/*public interface IVehicle
{
    void Start();
    void Stop();
}
public class Car: IVehicle
{
    public void Start()
    {
        Console.WriteLine("Car Started  was self");
    }
    public void Stop()
    {
        Console.WriteLine("Car Stopped was break");
    }
}
public class Truck : IVehicle
{
    public void Start()
    {
        Console.WriteLine("Truck was started a key ");
    }
    public void Stop()
    {
        Console.WriteLine("Truck was stopped");
    }
}
class Program
{
    static void Main()
    {
        IVehicle vehicle = new Car();
        vehicle.Start();
        vehicle.Stop();

        IVehicle vehicle1 = new Truck();
        vehicle1.Start();
        vehicle1.Stop();

            }
}*/

//4.
/*public interface ILogger
{
    void Log(string message);
}

public class FileLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Writting '{message}' to a file");
    }
}
public class DatabaseLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Writting '{message}' to the database");
    }
}
public class CloudLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"Writting '{message}' to the  cloud");
    }
}
public class LoggingService
{
    private readonly ILogger _logger;

    public LoggingService(ILogger logger)
    {
        _logger = logger;
    }
    public void LogMessage(string message)
    {
        _logger.Log(message);
    }
}
class Program
{
    static void Main()
    {
        LoggingService fileService = new LoggingService(new FileLogger());
        fileService.LogMessage("file log entry");

        LoggingService dbService = new LoggingService(new DatabaseLogger());
        dbService.LogMessage("Database log entry");

        LoggingService cloudService = new LoggingService(new CloudLogger());
        cloudService.LogMessage("cloud log entry");
    }
}*/

//5.
/*public interface ICamera
{
    void TakePhoto();
    void RecordVideo();
}

public interface IMusicPlayer
{
    void PlayMusic(string song);
    void StopMusic();
}

public class SmartPhone : ICamera, IMusicPlayer
{
    public void TakePhoto()
    {
        Console.WriteLine("Photo taken with SmartPhone");
    }
    public void RecordVideo()
    {
        Console.WriteLine("Video recorded with SmartPhone");
    }
    public void PlayMusic(string song)
    {
        Console.WriteLine($"Playing song: {song}");
    }
    public void StopMusic()
    {
        Console.WriteLine("Music Stopped");
    }
}
class Program
{
    static void Main()
    {
        SmartPhone phone = new SmartPhone();

        phone.TakePhoto();
        phone.RecordVideo();

        phone.PlayMusic("Tum Hi Ho");
        phone.StopMusic();
    }
}*/

//ABSTRACT EXAMPLE
//1.
/*abstract class BankAccount
{
    public string AccountHolder {get; set;}
    public double Balance {get; set;}

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"{amount} deposited. New Balance: {Balance}");
    }
    public void Withdraw(double amount)
    {
        Balance -= amount;
        Console.WriteLine($"{amount} withdrawn. New Balance: {Balance}");
    }
    public abstract void CalculateInterest();
   
}

class SavingsAccount : BankAccount
{
    public override void CalculateInterest()
    {
        double interest = Balance * 0.04;
        Console.WriteLine($"Savings Account Interest: {interest}");
    }
}

class CurrentAccount : BankAccount
{
    public override void CalculateInterest()
    {
        Console.WriteLine("Current Account has no interest");
    }
}
class Program
{
    static void Main()
    {
        BankAccount savings = new SavingsAccount {AccountHolder = "Rahul", Balance = 1000};
        savings.Deposit(500);
        savings.CalculateInterest();

        BankAccount current = new CurrentAccount {AccountHolder = "Anjel", Balance =200};
        current.Withdraw(300);
        current.CalculateInterest();
    }
}*/

//2.
public abstract class Vehicle
{
    public string Brand {get; set;}
    public int Speed {get; set;}

    public abstract void StartEngine();
    public abstract void StopEngine();


public void FuelUp()
    {
        Console.WriteLine($"{Brand} is fueling up...");
    }
}
public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine($"{Brand} car engine started with a key ignition");
    }
    public override void StopEngine()
    {
        Console.WriteLine($"{Brand} car engine stopped");
    }

}

public class Bike : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine($"{Brand} bike engine started with a kick start.");
    }

    public override void StopEngine()
    {
        Console.WriteLine($"{Brand} bike engine stopped");
    }
}

class Program
{
    static void Main()
    {
        Vehicle myCar = new Car {Brand = "Toyata"};
        Vehicle myBike = new Bike {Brand = "Honda"};

        myCar.StartEngine();
        myBike.StartEngine();

        myCar.FuelUp();
        myBike.FuelUp();


    }
}