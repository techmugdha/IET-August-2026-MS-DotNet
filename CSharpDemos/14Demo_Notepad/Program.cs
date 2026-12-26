namespace _14Demo_Notepad
{
    // Open/ CLosed Principle : Applications should be open for extensions but closed for modification.
    internal class Program
    {
        static void Main(string[] args)
        {
            #region first approach based on language
            //Notepad notepad = new Notepad(null);// 

            ////notepad.Cut();
            ////notepad.Copy();
            ////notepad.Paste();
            //notepad.DoSpellCheck();

            //Notepad notepad2 = new Notepad("gr");
            //notepad2.DoSpellCheck();

            //Notepad notepad3 = new Notepad("sp");
            //notepad3.DoSpellCheck(); 
            #endregion

            Notepad notepad = new Notepad(null);// English
            notepad.DoSpellCheck();

            SpellCheckerFactory factory = new SpellCheckerFactory();
            ISpellCheck germanChecker = factory.GetSomeSpellChecker("gr");

            Notepad notepad2 = new Notepad(germanChecker);
            notepad2.DoSpellCheck();

            ISpellCheck spanisgChecker = factory.GetSomeSpellChecker("sp");

            Notepad notepad3 = new Notepad(spanisgChecker);
            notepad3.DoSpellCheck();

            KlingonSpellChecker kobj = new KlingonSpellChecker();
            Notepad notepad4 = new Notepad(kobj);
            notepad4.DoSpellCheck();

            HindiSpellChecker hobj = new HindiSpellChecker();

            Notepad hnp = new Notepad(hobj);
            hnp.DoSpellCheck();
        }
    }

    public class Notepad
    {
        // USP
        //SpellCheckerFactory factory = new SpellCheckerFactory();
        private ISpellCheck _checker = null;
        // Constructor level Dependency Injection Pattern : when application is dependent on some interface/ abstract entity type, but can not exactly say which type it would be, we achive loose coupling with actaul entity objects and super dependency on commaon container entities.
        public Notepad(ISpellCheck checker)
        {
            if (checker == null)
            {
                _checker = new EnglishSpellChecker();
            }
            else
            {
                _checker = checker;
            }
        }
        //public Notepad(string lang)
        //{
        //    if (lang == null)
        //    {
        //        _checker = new EnglishSpellChecker();
        //    }
        //    else 
        //    {
        //        _checker = factory.GetSomeSpellChecker(lang);
        //    }
        //}
        public void Cut()
        {
            Console.WriteLine("Cut");
        }
        public void Copy()
        {
            Console.WriteLine("Copy");
        }
        public void Paste()
        {
            Console.WriteLine("Paste");
        }
        public void DoSpellCheck()
        {
            // mini - project
            // spellcheck, UI, searching
            // huge code .. 

            _checker.SpellCheck();
        }
    }
    public interface ISpellCheck
    {
        void SpellCheck();
    }
    public class SpellCheckerFactory
    {
        public ISpellCheck GetSomeSpellChecker(string lang)
        {
            ISpellCheck _somechecker = null;
            switch (lang)
            {
                case "en":
                    _somechecker = new EnglishSpellChecker();
                    break;
                case "gr":
                    _somechecker = new GermanSpellChecker();
                    break;
                case "sp":
                    _somechecker = new SpanishSpellChecker();
                    break;
                default:
                    _somechecker = new EnglishSpellChecker();
                    break;
            }

            return _somechecker;
        }
    }
    public class EnglishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            // mini - project
            // spellcheck, UI, searching
            // huge code .. 
            Console.WriteLine("English Spell Checking done!");
        }
    }

    public class GermanSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            // mini - project
            // spellcheck, UI, searching
            // huge code .. 
            Console.WriteLine("German Spell Checking done!");
        }
    }
    public class SpanishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            // mini - project
            // spellcheck, UI, searching
            // huge code .. 
            Console.WriteLine("Spanish Spell Checking done!");
        }
    }

    public class KlingonSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            // mini - project
            // spellcheck, UI, searching
            // huge code .. 
            Console.WriteLine("Klingon Spell Checking done!");
        }
    }

    public class HindiSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            // mini - project
            // spellcheck, UI, searching
            // huge code .. 
            Console.WriteLine("Hindi Spell Checking done!");
        }
    }
}
