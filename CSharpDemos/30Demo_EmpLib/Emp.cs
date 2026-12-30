using _29Demo_CompanyAttrLib;
using System.Text.Json.Serialization;

namespace _30Demo_EmpLib
{
	[Serializable]
	[Company(CompanyName ="BVS")]
    public class Emp
    {
		private int _Id;
		private string _Name;
		private string _Address;

        [Developer(DeveloperName ="Pranav")]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        [Developer(DeveloperName = "Piyush")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        [Developer(DeveloperName = "Kushal")]
        public string Address
		{
			get { return _Address; }
			set { _Address = value; }
		}	

	}
}
