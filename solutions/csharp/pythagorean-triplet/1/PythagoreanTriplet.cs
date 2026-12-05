public static class PythagoreanTriplet
{
    public static IEnumerable<(int a, int b, int c)> TripletsWithSum(int sum)
    {
        List<(int a, int b, int c)> triplets = new List<(int, int, int)>();
        
        for(int a = 3; a < sum / 3; a++)
        {
            for(int b = a + 1; b <= (sum - a)/2; b++)
            {
                int c = sum - a - b;
                if(((long)a * (long)a) + ((long)b * (long)b) == ((long)c * (long)c)) {
                    triplets.Add((a, b, c));
                }
            }
        }

        return triplets;
    }
}