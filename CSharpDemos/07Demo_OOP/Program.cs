namespace _07Demo_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter no");
            int no = Convert.ToInt32(Console.ReadLine());
            // CST - Datatypes 
            Type noType = no.GetType();
            Console.WriteLine(noType.ToString());

            Console.WriteLine("Enter double no / salary");
            double salary = Convert.ToDouble(Console.ReadLine());
            Type salType = salary.GetType();
            Console.WriteLine(salType.ToString());

            Console.WriteLine("Is Active : true/false");
            bool isActive = Convert.ToBoolean(Console.ReadLine());
            Type isActiveType = isActive.GetType();
            Console.WriteLine(isActiveType.ToString());
            //if (isActiveType.ToString() == "System.Boolean")
            //{
                
            //}

            string str = string.Format("No : {0}, Salary: {1}, isActive: {2}",no,salary,isActive);
            Console.WriteLine(str);
            
            // String Interploation Syntax: 
            Console.WriteLine($"No : {no}, Salary: {salary}, isActive: {isActive}");


        }
    }
}
