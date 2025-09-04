int[] numbers = [17, 11, 40, 18, 51, 24, 29, 36, 12, 45];
int windowSize = 3;

Console.WriteLine("**************************************");
Console.WriteLine($"MaxSumWithBruteForce: {MaxSumWithBruteForce(numbers, windowSize)}");
Console.WriteLine($"MaxSumWithFixedSlideingWindow: {MaxSumWithFixedSlideingWindow(numbers, windowSize)}");
Console.WriteLine("**************************************");

var randomOneMillionNumber = Enumerable.Range(1, 1_000_000).OrderBy(_ => Random.Shared.Next()).ToArray();
var newWindowSize = 30000;

Console.WriteLine("_______________________________________");
Console.WriteLine($"MaxSumWithBruteForce: {MaxSumWithBruteForce(randomOneMillionNumber, newWindowSize)}");
Console.WriteLine($"MaxSumWithFixedSlideingWindow: {MaxSumWithFixedSlideingWindow(randomOneMillionNumber, newWindowSize)}");
Console.WriteLine("_______________________________________");

int MaxSumWithFixedSlideingWindow(int[] source, int windowSize)
{
    int maxSum = 0, windowSum = 0;

    for (int i = 0; i < windowSize; i++)
        windowSum += source[i];

    maxSum = windowSum;

    for (int i = windowSize; i < source.Length; i++)
    {
        windowSum += source[i] - source[i - windowSize];
        maxSum = Math.Max(maxSum, windowSum);
    }
    return maxSum;
}

int MaxSumWithBruteForce(int[] source, int windowSize)
{
    int maxSum = int.MinValue;

    for (int i = 0; i <= source.Length - windowSize; i++)
    {
        int windowSum = 0;

        for (int j = i; j < i + windowSize; j++)
            windowSum += source[j];

        maxSum = Math.Max(maxSum, windowSum);
    }
    return maxSum;
}