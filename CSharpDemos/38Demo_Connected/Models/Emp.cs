namespace _38Demo_Connected.Models
{
    // POCO Entity / Buissness Model Layer
    public class Emp
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }

        public void EmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }
}
