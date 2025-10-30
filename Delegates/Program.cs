using System;
namespace Delegates
{
    public class Calculator
    {
        public int num1 { get; set; }
        public int num2 { get; set; }

        public int Add(int num1,int num2)
        {
            return num1 + num2;
        }
        public int Sub(int num1, int num2)
        {
            return num1 - num2;
        }

        public int Mul(int num1, int num2)
        {
            return num1 * num2;
        }
        public int Div(int num1, int num2)
        {
            return num1 / num2;
        }
        public int Even(int num1, int num2)
        {
            if (num1 % num2 == 0)
            {
                Console.WriteLine(" even number");
                return 1; // 0 means "not even"
            }
            else
            {
                Console.WriteLine(" not even number");
                return 0; // 1 means "even"
            }
        }

    }
    public delegate int calculationDel(int num1,int num2);
    public class Person
    { 
       
        public string Name { get; set; }
        public string Email { get; set; }
       
        public void handler(string Name,string Email )
        {
            Console.WriteLine($"Name:{Name}\n Email:{Email}");
        }


    }
    public delegate void DelegateFunctionReference(string Name,string Email);
    public class Programs
    {
        public class User
        {
            public int Id { get; set; }
            public string Name { get; set; }

            public string Email { get; set; }

            public void PrintMe(int Id, string Name, string Email)
            {
                Console.WriteLine($"Id: {Id}, Name: {Name}, Email: {Email}");
            }

            public void display(int Id, string Name, string Email)
            {
                Console.WriteLine($"Id: {Id}, Name: {Name}, Email: {Email}");
            }

        }

        public delegate void MyDelegate(int Id, string Name, string Email);
        static void Main()
        {
            User? us1 = new User();
            //MyDelegate dell = new MyDelegate(us1.PrintMe);
            MyDelegate dell = us1.PrintMe;
            MyDelegate dell1 = us1.display;
            // dell(1, "Naveed", "naveed@example.com");  // Call delegate
            dell.Invoke(1, "Naveed", "naveed@example.com");
            dell1(1, "Naveed", "naveed@example.com");


           Person person = new Person();
           DelegateFunctionReference referenceVariable = new DelegateFunctionReference(person.handler);
           referenceVariable.Invoke("Naveed", "kapoor");


            Calculator cal = new Calculator();
            calculationDel delvar1 = new calculationDel(cal.Add);
            calculationDel delvar2 = new calculationDel(cal.Sub);
            calculationDel delvar3 = new calculationDel(cal.Mul);
            calculationDel delvar4 = new calculationDel(cal.Div);
            calculationDel delvar5 = new calculationDel(cal.Even);

            calculationDel mainDel = delvar1 + delvar2 + delvar3 + delvar4 + delvar5;
           // mainDel.Invoke(2, 2);
            Delegate[] invocationList = mainDel.GetInvocationList();

            //foreach (var function in invocationList) 
            //{
            //    Console.WriteLine(function.Method.Name);


            //}
            foreach (calculationDel functionInvoke in invocationList)
            {
               var inv= functionInvoke.Invoke(4, 3);
                Console.WriteLine($"{functionInvoke.Method.Name}={inv}");
            }
          

        }
    }
}
//list sort Icomparable


