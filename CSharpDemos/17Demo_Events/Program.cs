namespace _17Demo_Events
{
    public delegate void MyResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();


            // button1.Click += new EventHandler(button1_Click);
            student._Pass += new MyResultHandler(student.Pass_Stud);
            student._Fail += new MyResultHandler(student.Fail_Stud);

            // second coupling 
            student._Pass += student.EmailResult;
            student._Fail += student.SMSResult;

            Console.WriteLine("Enter your marks: ");
            student.Marks = Convert.ToInt32(Console.ReadLine());

            student.NotifyResult(student.Marks);

          

            //student.NotifyResultViaEmailORSMS(student.Marks);


            #region Only Delegate demo 
            //MyResultHandler pass = new MyResultHandler(student.Pass_Stud);

            //MyResultHandler fail = student.Fail_Stud;

            //if (student.Marks > 40)
            //{
            //    pass(student.Marks);
            //}
            //else
            //{
            //    fail(student.Marks);
            //} 
            #endregion

        }
    }

    public class Student
    {
        // Events: it should be decalred only within the classes.
        // can be declared inside the class.

        public event MyResultHandler _Pass;
        public event MyResultHandler _Fail;

        private int _Marks;
        public int Marks
        {
            set 
            {
                _Marks = value;
                //if (_Marks > 40)
                //{
                //    //Pass_Stud(_Marks);
                //    //if(_Pass != null)
                //    //    _Pass(_Marks);

                //    _Pass ?.Invoke(_Marks);
                //}
                //else
                //{
                //    //Fail_Stud(_Marks);
                //    //_Fail(_Marks);
                //    _Fail?.Invoke(_Marks);
                //}
            }
            get 
            {
                return _Marks;
            }
        }

        public void NotifyResult(int marks)
        {
            if (marks > 40)
            {
                //_Pass(marks);
                //_Pass.Invoke(marks);
                _Pass?.Invoke(marks);
            }
            else
            {
                _Fail?.Invoke(marks);
            }
        }
        //public void NotifyResultViaEmailORSMS(int marks)
        //{
        //    if (marks > 40)
        //    {
        //        _Pass?.Invoke(marks);
        //    }
        //    else
        //    {
        //        _Fail?.Invoke(marks);
        //    }
        //}
        public void Pass_Stud(int marks)
        {
            Console.WriteLine($"Congratulations! you have passed with {marks} marks!!!");
        }
        public void Fail_Stud(int marks)
        {
            Console.WriteLine($"Congratulations! you have failed with {marks} marks!!!");
        }

        public void EmailResult(int marks)
        {
            Console.WriteLine($"Email sent : {marks}");
        }
        public void SMSResult(int marks)
        {
            Console.WriteLine($"SMS sent : {marks}");
        }
    }
}
