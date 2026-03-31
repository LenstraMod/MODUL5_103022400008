using System;
using System.Collections.Generic;
using System.Text;

namespace MODUL5_103022400008
{
    public class SimpleDatabase<T>
    {
        List<T> StoredData;
        List<DateTime> inputDates;

        public SimpleDatabase()
        {
            this.StoredData = new List<T>();
            this.inputDates = new List<DateTime>();
        }

        public void addNewData(T data)
        {
            this.StoredData.Add(data);
            this.inputDates.Add(System.DateTime.Now);
        }

        public void printAllData()
        {
            for (int i = 0; i < StoredData.Count; i++)
            {
                Console.WriteLine("Data ke-" + (i+1) + " berisi: " + StoredData[i] + " , yang disimpan pada waktu UTC: " + inputDates[i]);
            }
        }
    }
}
