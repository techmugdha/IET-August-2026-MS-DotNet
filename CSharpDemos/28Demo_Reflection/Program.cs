using System.Reflection;

namespace _28Demo_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = @"D:\2026\DotNet\IET Aug 2026\CSharpDemos\27Demo_CMathLib\bin\Debug\net10.0\27Demo_CMathLib.dll";

            Assembly asmRef = Assembly.LoadFrom(path);

            Type[] allTypes = asmRef.GetTypes();

            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];
                //Console.WriteLine(type.FullName);// CMath

                MethodInfo[] allMethods = type.GetMethods();

                for (int j = 0; j < allMethods.Length; j++)
                {

                    string methodSignature = "";

                    MethodInfo method = allMethods[j];

                    // System.Int32 Add(
                    methodSignature = methodSignature + method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] allParameters = method.GetParameters();
                    for (int k = 0; k < allParameters.Length; k++)
                    {
                       ParameterInfo currentParameter =  allParameters[k];

                        // System.Int32 Add(System.Int32 x,System.Int32 y,
                        methodSignature = methodSignature + currentParameter.ParameterType.ToString() + " " + currentParameter.Name + ",";

                    }
                    // System.Int32 Add(System.Int32 x,System.Int32 y)
                    // Type GetType()
                    methodSignature = methodSignature.TrimEnd(',');
                    methodSignature = methodSignature + ")";
                    Console.WriteLine(methodSignature);

                    //Console.WriteLine(method.Name);
                    // System.Int32 Add(System.Int32 x, System.Int32 y)
                    // System.Int32 Sub(System.Int32 x, System.Int32 y)
                    // Type GetType()

                }
            }
        }
    }
}
