using ConsoleApp4;

List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

List<int> evenNumbers = Filter.ApplyFilter(numbers, n => n % 2 == 0);

evenNumbers.ForEach(n => Console.WriteLine(n));
