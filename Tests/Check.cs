using System;
using System.IO;
public class Check {
    public static void Run(string path){
        var s=new OrderSeries(File.ReadAllText(path));
        if(s.Average!=200 || s.Values.Length!=6 || Math.Abs(s.Forecast-308)>0.001)
            throw new Exception("Sample forecast "+s.Forecast);
        const string h="Month,Orders\n";
        if(new OrderSeries(h+"A,1\nB,2\nC,3").Forecast!=4) throw new Exception();
        if(new OrderSeries(h+"A,5\nB,2\nC,0").Forecast!=0) throw new Exception();
        if(new OrderSeries(h+"A,0\nB,0\nC,0").Slope!=0) throw new Exception();
        foreach(var bad in new[]{"","A,1\nB,2","A,1\nB,-2\nC,3","A,1\nA,2\nB,3","A,1\nB,x\nC,3"}){
            try {new OrderSeries(h+bad);throw new Exception("Accepted "+bad);}
            catch(FormatException){}
        }
        Console.WriteLine("9 checks passed");
    }
}


