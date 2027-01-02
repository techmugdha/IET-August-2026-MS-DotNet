using _41Demo_EntityFramework.DAL;
using _41Demo_EntityFramework.Models;
using _41Demo_EntityFramework.Repositories;

namespace _41Demo_EntityFramework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Code First Approach of EF

            IETDbContext contextObj = new IETDbContext();

            EmpRepository empRepo = new EmpRepository(contextObj);

            while (true)
            {
                Console.WriteLine("1. Select ,2. Select By Id, 3. Insert, 4. Update, 5. Delete");
                int ch = Convert.ToInt32(Console.ReadLine());

                switch (ch)
                {
                    case 1:
                       var allEmps = empRepo.GetAll();
                        foreach (var emp in allEmps)
                        {
                            Console.WriteLine($"Id: {emp.Id}, Name: {emp.Name}, Address: {emp.Address}");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Enter id to be searched: ");
                        int idTobSearched = Convert.ToInt32(Console.ReadLine());
                      Emp emp1 = empRepo.GetById(idTobSearched);
                        if (emp1 != null)
                        {
                            Console.WriteLine($"Id: {emp1.Id}, Name: {emp1.Name}, Address: {emp1.Address}");
                        }
                        break;
                    case 3:
                        Emp empToBeInserted = new Emp();

                       
                        Console.WriteLine("Enter Name : ");
                        empToBeInserted.Name = Console.ReadLine();

                        Console.WriteLine("Enter Address : ");
                        empToBeInserted.Address = Console.ReadLine();

                        empRepo.Add(empToBeInserted);
                        Console.WriteLine("Insert Done!");
                        break;
                    case 4:
                        Emp empToBeUpdated = new Emp();

                        Console.WriteLine("Enter Id : ");
                        empToBeUpdated.Id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter Name : ");
                        empToBeUpdated.Name = Console.ReadLine();

                        Console.WriteLine("Enter Address : ");
                        empToBeUpdated.Address = Console.ReadLine();

                        empRepo.Update(empToBeUpdated);
                        Console.WriteLine("Update Done!");
                        break;
                    case 5:
                        Console.WriteLine("Enter Id to be deleted: ");
                        int idToBeDeleted = Convert.ToInt32(Console.ReadLine());
                        empRepo.Delete(idToBeDeleted);
                        Console.WriteLine("Delete Done");

                        break;
                    default:
                        Console.WriteLine("Invalid Choice");
                        break;
                }

                Console.WriteLine("Do you want to continue? y/n: ");
                string ynChoice = Console.ReadLine().ToLower();
                if (ynChoice == "n")
                {
                    break;
                }
            }
        }
    }
}
