int[] numbers = [2, 7, 8, 18, 20, 24, 29, 36, 40, 45, 51, 53, 60, 65, 69, 77, 81, 85, 91, 97];

int target = 65;

var index = ContainsIterative(numbers, target); ;
index = ContainsRecursion(numbers, target, 0, numbers.Length - 1);

Console.WriteLine($"{target} {(index != -1 ? $"found at index `{index}`." : "not found.")}");

int ContainsIterative(int[] source, int target)
{
  int left = 0;
  int right = source.Length - 1;

  while (left <= right)
  {
    int mid = left + (right - left) / 2;

    if (source[mid] == target)
      return mid;
    else if (source[mid] > target)
      right = mid - 1;
    else
      left = mid + 1;

  }

  return -1;
}

int ContainsRecursion(int[] source, int target, int left, int right)
{
  if (left > right)
    return -1;
  int mid = left + (right - left) / 2;

  if (source[mid] == target)
    return mid;
  else if (source[mid] > target)
    return ContainsRecursion(source, target, left, mid - 1);
  else
    return ContainsRecursion(source, target, mid + 1, right);
}