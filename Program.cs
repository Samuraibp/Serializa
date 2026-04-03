using System.Text.Json;
using System.Text.Json.Serialization;

namespace SerializationExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IntArray arr = new IntArray();
            arr.Input();

            Console.WriteLine("1 - Remove prime numbers");
            Console.WriteLine("2 - Remove Fibonacci numbers");

            int.TryParse(Console.ReadLine(), out int choice);

            if (choice == 1)
                arr.Filter(arr.IsPrime);
            else
                arr.Filter(arr.IsFibonacci);

            Console.WriteLine("\nAfter filtering:");
            arr.PrintArray();

            string path = "array.json";
            var options = new JsonSerializerOptions { WriteIndented = true };

            using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                JsonSerializer.Serialize(fs, arr, options);
            }
            Console.WriteLine("\nSaved to file using FileStream");

            
            arr.Arr = null;

            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                arr = JsonSerializer.Deserialize<IntArray>(fs, options);
            }

            Console.WriteLine("\nAfter loading from FileStream:");
            arr?.PrintArray();
        }
    }

    [Serializable]
    class IntArray
    {
        [JsonPropertyName("numbers")]
        public int[]? Arr { get; set; }

        public delegate bool FilterDelegate(int x);

        public void Input()
        {
            Console.WriteLine("Enter the length of the array: ");
            int.TryParse(Console.ReadLine(), out int N);
            Arr = new int[N];

            for (int i = 0; i < N; i++)
            {
                Console.Write("Enter a number: ");
                int.TryParse(Console.ReadLine(), out int num);
                Arr[i] = num;
            }
            Console.WriteLine();
        }

        public void Filter(FilterDelegate filter)
        {
            if (Arr == null) return;

            int count = 0;
            foreach (int x in Arr)
                if (!filter(x)) count++;

            int[] newArr = new int[count];
            int index = 0;
            foreach (int x in Arr)
                if (!filter(x)) newArr[index++] = x;

            Arr = newArr;
        }

        public bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        public bool IsFibonacci(int n)
        {
            bool IsPerfectSquare(int x)
            {
                int s = (int)Math.Sqrt(x);
                return s * s == x;
            }
            return IsPerfectSquare(5 * n * n + 4) || IsPerfectSquare(5 * n * n - 4);
        }

        public void PrintArray()
        {
            if (Arr != null)
            {
                foreach (int i in Arr)
                    Console.Write(i + " ");
                Console.WriteLine();
            }
        }
    }
}