using System;
using System.Linq;

public sealed class OrderSeries {
    public readonly string[] Labels;
    public readonly int[] Values;
    public readonly double Average, Slope, Forecast;
    public OrderSeries(string csv) {
        var rows=csv.Trim().TrimStart('\ufeff').Split('\n');
        if(rows[0].Trim()!="Month,Orders" || rows.Length<4 || rows.Length>13)
            throw new FormatException("Expected Month,Orders and 3 to 12 data rows.");
        int n=rows.Length-1;
        Labels=new string[n]; Values=new int[n];
        for(int i=0;i<n;i++) {
            var fields=rows[i+1].Trim().Split(',');
            if(fields.Length!=2 || fields[0].Length<1 || fields[0].Length>8 ||
                !fields[0].All(char.IsLetterOrDigit) || Labels.Contains(fields[0]) ||
                !int.TryParse(fields[1],out Values[i]) || Values[i]<0)
                throw new FormatException("Invalid label or count on line "+(i+2));
            Labels[i]=fields[0];
        }
        Average=Values.Average();
        double center=(n-1)/2.0, xy=0, xx=0;
        for(int i=0;i<n;i++) {
            double x=i-center;
            xy+=x*(Values[i]-Average);
            xx+=x*x;
        }
        Slope=xy/xx;
        Forecast=Math.Max(0,Average+Slope*(n-center));
    }
}
