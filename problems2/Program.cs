public class s2
{
    
    
        public static string CalculateAge(int birth, int yearTo)
        {
            int age = yearTo - birth;

        
      
            return $"You are {age} years old.";
        }


    public static string CreatePhoneNumber(int[] numbers)
    {
        var first =string.Concat(numbers .Take(3));
        var second =string.Concat( numbers.Skip(3).Take(3));
        var third =string.Concat( numbers.Skip(6).Take(4));
        return $"({first}) {second}-{third}";
        
       

    }

    //public static int MostFrequentItemCount(int[] collection)
    //{
    //    var count = collection.GroupBy(x => x).OrderByDescending(x => x.Count()).Select(g=>g.Key).First();

    //    return count;

    //}
    public static int MostFrequentItemCount(int[] collection)
    {
        int c = 0;
        for (int i = 0; i < collection.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < collection.Length; j++)
            {
                if (collection[i] == collection[j])
                {
                    count++;
                }
            }
            if (count > c)
            {
                c = count;
            }
        }

        return c;

    }

    //public static bool LetterCheck(string[] arr)
    //{
    //    for (int i = 0; i < arr[1].Length; i++)
    //    {
    //        if (!arr[0].Contains(arr[1][i]))
    //        {
    //            return false;
    //        }
    //    }
    //    return true;
    //}


    public static bool LetterCheck(string[] arr)
    {
        string firs = arr[0].ToLower();
        string sec = arr[1].ToLower();
        foreach(char c in sec)
        {
            if (!firs.Contains(c))
            {
                return false;
            }
        }

        return true;
    }


    public static string CaffeineBuzz(int n)
    {
        bool hasWord = false;
        bool addScript = false;

        string result = "";

        if (n % 3 == 0 && n % 4 == 0)
        {
            result = $"Coffee{5}";
            hasWord = true;
        }
        else if (n % 3 == 0)
        {
            result = "Java";
            hasWord = true;
        }

        if (n % 2 == 0)
        {
            addScript = true;
        }

        if (hasWord && addScript)
        {
            result += "Script";
        }

        return hasWord ? result : "mocha_missing!";
    }




    public static void Main(string[] args)
    {
        //int[] arr = { 3, 3, 2, 1, 3, 2, 4, 4, 4 };
        //Console.WriteLine(MostFrequentItemCount(arr));
        //string[] arr = { "trances", "nectar" };
        //Console.WriteLine(LetterCheck(arr));
        //Console.WriteLine(CalculateAge(2003,2026));
       
        Console.WriteLine(CreatePhoneNumber(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 }));


    }
}
