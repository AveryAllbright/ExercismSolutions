public static class LineUp
{
    public static string Format(string name, int number)
    {
        string ordinal = "th";
        string numberStr = number.ToString();

        if(numberStr.Last() == '1' && !numberStr.EndsWith("11")) ordinal = "st";
       if(numberStr.Last() == '2' && !numberStr.EndsWith("12")) ordinal = "nd";
        if(numberStr.Last() == '3' && !numberStr.EndsWith("13")) ordinal = "rd";

        return $"{name}, you are the {number}{ordinal} customer we serve today. Thank you!";
        
    }
}
