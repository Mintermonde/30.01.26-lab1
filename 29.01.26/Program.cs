namespace ArrayProcessing
{
    abstract class Aggau
    {        public abstract Aggau Add(Aggau other);
        public abstract void ForEach();
    }
    sealed class SortArray : Aggau
    {
        private List<int> data = new();

        public IReadOnlyList<int> Data => data;

        public SortArray(IEnumerable<int> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            data = items.ToList();
        }

        public override Aggau Add(Aggau other)
        {
            if (other is not SortArray sa)
                throw new ArgumentException("Несовместимый тип для операции сложения.");

            var union = data.Union(sa.data).ToList();
            return new SortArray(union);
        }

        public override void ForEach()
        {
            data.Sort();
            Console.WriteLine("Отсортированные элементы: " + string.Join(", ", data));
        }

        public override string ToString()
        {
            return $"SortArray [{string.Join(", ", data)}]";
        }
    }

    sealed class XorArray : Aggau
    {
        private List<int> data = new();

        public IReadOnlyList<int> Data => data;

        public XorArray(IEnumerable<int> items)
        {
            if (items == null) throw new ArgumentNullException(nameof(items));
            data = items.ToList();
        }

        public override Aggau Add(Aggau other)
        {
            if (other is not XorArray xa)
                throw new ArgumentException("Несовместимый тип для операции сложения.");

            int minLen = Math.Min(data.Count, xa.data.Count);
            var result = new int[minLen];
            for (int i = 0; i < minLen; i++)
                result[i] = data[i] ^ xa.data[i];

            return new XorArray(result);
        }

        public override void ForEach()
        {
            Console.Write("Корни элементов: ");
            foreach (var value in data)
                Console.Write($"{Math.Sqrt(value):F2} ");
            Console.WriteLine();
        }

        public override string ToString()
        {
            return $"XorArray [{string.Join(", ", data)}]";
        }
    }

    internal static class Program
    {
        private static void Main()
        {
            Console.Write("Введите количество элементов первого SortArray: ");
            int n1 = int.Parse(Console.ReadLine()!);
            var list1 = new int[n1];
            for (int i = 0; i < n1; i++)
            {
                Console.Write($"  Элемент {i + 1}: ");
                list1[i] = int.Parse(Console.ReadLine()!);
            }
            SortArray sa1 = new(list1);

            Console.Write("Введите количество элементов второго SortArray: ");
            int n2 = int.Parse(Console.ReadLine()!);
            var list2 = new int[n2];
            for (int i = 0; i < n2; i++)
            {
                Console.Write($"  Элемент {i + 1}: ");
                list2[i] = int.Parse(Console.ReadLine()!);
            }
            SortArray sa2 = new(list2);

            Aggau saSum = sa1.Add(sa2);
            Console.WriteLine("\nРезультат объединения множеств: " + saSum);
            saSum.ForEach();

            Console.Write("\nВведите количество элементов первого XorArray: ");
            int m1 = int.Parse(Console.ReadLine()!);
            var listX1 = new int[m1];
            for (int i = 0; i < m1; i++)
            {
                Console.Write($"  Элемент {i + 1}: ");
                listX1[i] = int.Parse(Console.ReadLine()!);
            }
            XorArray xa1 = new(listX1);

            Console.Write("Введите количество элементов второго XorArray: ");
            int m2 = int.Parse(Console.ReadLine()!);
            var listX2 = new int[m2];
            for (int i = 0; i < m2; i++)
            {
                Console.Write($"  Элемент {i + 1}: ");
                listX2[i] = int.Parse(Console.ReadLine()!);
            }
            XorArray xa2 = new(listX2);

            Aggau xaSum = xa1.Add(xa2);
            Console.WriteLine("\nРезультат XOR: " + xaSum);
            xaSum.ForEach();
        }
    }
}