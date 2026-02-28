namespace sassion_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region Q1
            //    public class BankAccount 
            //{ public string Owner; public double Balance;
            //    public void Withdraw(double amount) 
            //    { Balance -= amount; } }
            //1_ private field/ قيمه ممكن نبقا سالب
            //2_private double balance/should be private to prevent direct access and modification from outside the class /يمنع سحب مبلغ اكبر من الرصيد 
            //3_علشان ممكنش نسمح بسحب مبلغ اكبر من الرصيد وغير امن
            #endregion
            #region Q2
            //What is the difference between a field and a property in C#? Can a property contain logic? Give an example of a read-only property that returns a calculated value
            //A field is a variable that is declared directly in a class or struct and can be accessed and modified directly.
            //A property, on the other hand, is a member that provides a flexible mechanism to read, write, or compute the value of a private field. Properties can contain logic in their get and set accessors, allowing for validation, calculation, or other operations when getting or setting the value.
            //
            #endregion
            #region Q3
            //    public class StudentRegister 
            //{ private string[] names = new string[5];
            //    public string this[int index]
            //    { get { return names[index]; }
            //        set { names[index] = value; } } }
            //1_ indexer/يسمح لنا بالوصول الى عناصر المصفوفه باستخدام فهرس
            //2_هيعمل out of range exception لو حاولنا نصل لعنصر خارج حدود المصفوفه
            //3_ yes,index(int,string)

            #endregion
            #region Q4
            //    public class Order
            //{
            //    public static int TotalOrders = 0;
            //    public string Item;

            //    public Order(string item)
            //    {
            //        Item = item;
            //        TotalOrders++;
            //    }
            //}
            //1_ static member/مش مرتبط بأي كائن من الكلاس,item member/مرتبط بكل كائن من الكلاس
            //2_no, because TotalOrders is a static member and is shared among all instances of the Order class. It will keep track of the total number of orders created, regardless of how many Order objects are instantiated.

            #endregion
            #region Q5
            //cinema cinema = new Cinema();
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine("enter data for ticket {i+1}:");
            //    Console.WriteLine("enter movie name:");
            //    string movieName = Console.ReadLine();
            //    Console.WriteLine("enter seat number:");
            //    int seatNumber = int.Parse(Console.ReadLine());
            //    Console.WriteLine(price:);
            //    double price = double.Parse(Console.ReadLine());
            //    Ticket t = new Ticket(movieName, price);
                
                



            }



            #endregion
        }
    }
}
