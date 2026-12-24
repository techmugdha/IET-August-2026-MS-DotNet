using _03Demo_AgainDotNetCore.Logics;

//Single Responsiblity Principle (SRP) : UI generation
Console.WriteLine("Hello, World!");

MyClass obj = new MyClass();
obj.Display();

Emp emp = new Emp();
emp.DisplayEmp();

// logic other than UI generation should not be in this file
