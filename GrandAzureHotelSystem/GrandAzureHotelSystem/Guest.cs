using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrandAzureHotelSystem
{
    public class Guest
    {
        private static int totalGuestsCreated = 0;
        private string nationalID;
        private string fullName;

        public string NationalID { get { return nationalID; } }
        public string FullName { get { return fullName; }
            set
            {
                if (value == "" || value == null)
                {
                    Console.WriteLine("Name can not be empty");
                }
                else { fullName = value; }
            }
        }
        public Guest(string name, string id)
        {
            fullName = name;
            nationalID= id;
            totalGuestsCreated++;
        }
        public static int GetTotalGuestsCreated()
        {  return totalGuestsCreated; }

        public void DisplayInfo() { Console.WriteLine($" Guest Nam:{FullName}, National ID: {NationalID}"); }
    }
}
