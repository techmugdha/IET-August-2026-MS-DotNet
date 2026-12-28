namespace _16Demo_MulticastDel
{
    public delegate void MyEventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            AnnualFunctions obj = new AnnualFunctions();

            Console.WriteLine("Is Special Guest here: ");
            bool isHere = Convert.ToBoolean(Console.ReadLine());

            // Multicast delegate
            MyEventHandler del = new MyEventHandler(obj.Welcome);
            // += operator : Coupling operator
            del += new MyEventHandler(obj.Host);
            del += obj.Guest;

            if (isHere)
            {
                del += obj.SpecialGuest;
            }
            else 
            { 
                // -= operator :  Decoupling operator
                del -= obj.SpecialGuest;
            }

            del += obj.DancePerformances;
            del += obj.DinnerParty;
            del += obj.GoodBye;
            del += obj.Packup;

            // We are invoking all the methods sequentially here
            del();

            //MyEventHandler del2 = obj.Host;
            //del2;
            //MyEventHandler del3 = obj.Guest;
            //del3();
        }
    }
    public class AnnualFunctions
    {
        public void Welcome()
        {
            Console.WriteLine("Welcome everyone!");
        }
        public void Host()
        {
            Console.WriteLine("This is the event details.. lets continue..");
        }
        public void Guest()
        {
            Console.WriteLine("Guest: Blah blah blah ...");
        }

        public void SpecialGuest()
        {
            Console.WriteLine("SpecialGuest: Blah blah blah ...");
        }
        public void DancePerformances()
        {
            Console.WriteLine("Dance dance dance ...");
        }
        public void DinnerParty()
        {
            Console.WriteLine("Chalo khalo bhai khana...");
        }
        public void GoodBye()
        {
            Console.WriteLine("Hogaya...Chalo ghar jao...");
        }
        public void Packup()
        {
            Console.WriteLine("finally!!!!!");
        }
    }
}
