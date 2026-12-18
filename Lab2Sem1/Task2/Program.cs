namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyTime a = new MyTime(23, 59, 59);
            Console.WriteLine(a);                               
            Console.WriteLine(a.AddOneSecond());               
            Console.WriteLine(a.AddOneMinute());                
            Console.WriteLine(a.AddOneHour());                  
            Console.WriteLine(a.AddSeconds(-86400 * 2 - 5));    
            Console.WriteLine(new MyTime(10, 0, 0).Difference(new MyTime(9, 0, 0))); 
            Console.WriteLine(new MyTime(9, 30, 0).WhatLesson());  
            Console.WriteLine(new MyTime(7, 0, 0).WhatLesson());   
            Console.WriteLine(new MyTime(18, 0, 0).WhatLesson());
            //MyTime c = new MyTime(10, 0, 0);
            //MyTime d = new MyTime(9, 60, 0);

            //Console.WriteLine(c.Equals(d));
            //Console.WriteLine(c == d);         
        }
    }
}
