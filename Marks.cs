internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your marks in Maths: ");
            double a=Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter your marks in Physics: ");
            double b=Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter your marks in Chemistry: ");
            double c=Convert.ToDouble(Console.ReadLine());

            double per = (a + b + c) / 3;

            if (per >= 90 && per <= 100)
            {
                Console.WriteLine($"You got A+ with {per}%"); }


            else if (per >= 80 && per < 90) 
            {
                Console.WriteLine($"You got A with {per}%"); }


            else if (per >= 70 && per < 80) 
            {
                Console.WriteLine($"You got B+ with {per}%"); }


            else if (per >= 60 && per < 70) 
            {
                Console.WriteLine($"You got B with {per}%"); }

            else if (per >= 50 && per < 60) 
            {
                Console.WriteLine($"You got C+ with {per}%"); }
                                    
            else {
                Console.WriteLine($"You are fail with {per}%");
                }
            }
        }
    
