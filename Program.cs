using System;

namespace MODUL5_103022400008 
{
    public class Program 
    {
        public static void Main(string[] args) 
        {
            SimpleDatabase<int> db = new SimpleDatabase<int>();

            db.addNewData(10);
            db.addNewData(03);
            db.addNewData(02);

            db.printAllData();
        }
    }
}