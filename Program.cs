namespace MODUL5_103022400008 {
    public class Program {
        public static void Main(string[] args) 
        { 
            PemrosesData pd = new PemrosesData();

            int res = pd.DapatkanNilaiTerbesar<int>(10, 03, 02);

            Console.WriteLine("Nilai terbesar : " + res);
        }
    }
}