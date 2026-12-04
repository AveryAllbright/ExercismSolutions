public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string str, string substr) {
        return str.Substring(str.IndexOf(substr) + substr.Length);
    }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween(this string str, string first, string second) {
        return str.Substring(str.IndexOf(first) + first.Length, str.IndexOf(second) - str.IndexOf(first) - first.Length);
    }
    
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string str) => SubstringAfter(str, ": ");

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string str) => SubstringBetween(str, "[", "]");
}