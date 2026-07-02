public class s1
{


    public static string MakeUpperCase(string str)
    {
      string upper=  str.ToUpper();
        return upper;
    }

    //public static int TwiceAsOld(int dadYears, int sonYears)
    //{
    //    if (sonYears == 0)
    //    {
    //        return dadYears;
    //    }
    //    else
    //    {

    //        var t = sonYears * 2;
    //        if (t > dadYears)
    //        {
    //            return t - dadYears;
    //        }
    //        else return dadYears - t;
    //    }
    //}


    public static int TwiceAsOld(int dadYears, int sonYears)
    {
        return Math.Abs(dadYears - sonYears * 2);
    }

    public static string Bmi(double weight, double height)
    {
        var bmi = weight / Math.Pow(height, 2);
        if (bmi <= 18.5)
        {
            return "Underweight";
        }
        else if (bmi <= 25.0)
        {
            return "Normal";
        }
        else if (bmi <= 30.0)
        {
            return "Overweight";
        }
        else return "Obese";
    }
    public static void Main(string[] args)
    {
        //Console.WriteLine(MakeUpperCase("hello"));
        //Console.WriteLine(TwiceAsOld(30, 7));
        Console.WriteLine(Bmi(90, 1.80));



    }
}
    


