// int[] numbers = { 7, -2, 5, 7, 0, -2, 9 };
// int[] CopyArray(int[] numbers)
// {
//     int[] copy = new int[numbers.Length];

//     for (int i = 0; i < numbers.Length; i++)
//     {
//         copy[i] = numbers[i];
//     }

//     return copy;
// }
// Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
// int[] source = { 3, 1, 2 };
// int[] copy = CopyArray(source);
// copy[0] = 100;
// Console.WriteLine($"Оригинал: {string.Join(" ", source)}");
// Console.WriteLine($"Копия: {string.Join(" ", copy)}");

// int LinearSearch(int[] numbers, int target)
// {
//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if (numbers[i] == target)
//         {
//             return i;
//         }
//     }

//     return -1;
// }
// Console.WriteLine(LinearSearch(numbers, 7));
// Console.WriteLine(LinearSearch(numbers, -2));
// Console.WriteLine(LinearSearch(numbers, 9));
// Console.WriteLine(LinearSearch(numbers, 100));
// Console.WriteLine(LinearSearch(new int[0], 7));
// int LinearSearch(int[] numbers, int target)
// {
//     for (int i = 0; i < numbers.Length; i++)
//     {
//         if (numbers[i] == target)
//         {
//             return i;
//         }
//     }

//     return -1;
// }
// Console.WriteLine(LinearSearch(new int[] { 4, 8, 12 }, 12));
// Console.WriteLine(LinearSearch(new int[] { 12 }, 12));
// Console.WriteLine(LinearSearch(new int[0], 12));
// int BinarySearchFirst(int[] numbers, int target)
// {
//     int left = 0;
//     int right = numbers.Length - 1;
//     int result = -1;

//     while (left <= right)
//     {
//         int middle = left + (right - left) / 2;

//         if (numbers[middle] == target)
//         {
//             result = middle;
//             right = middle - 1;
//         }
//         else if (numbers[middle] < target)
//         {
//             left = middle + 1;
//         }
//         else
//         {
//             right = middle - 1;
//         }
//     }

//     return result;
// }
// int[] orderedExample = { -2, -2, 0, 5, 7, 7, 9 };
// Console.WriteLine(BinarySearchFirst(orderedExample, -2));
// Console.WriteLine(BinarySearchFirst(orderedExample, 7));
// Console.WriteLine(BinarySearchFirst(orderedExample, 9));
// Console.WriteLine(BinarySearchFirst(orderedExample, 6));
// Console.WriteLine(BinarySearchFirst(new int[0], 7));
// void BubbleSort(int[] numbers)
// {
//     for (int pass = 0; pass < numbers.Length - 1; pass++)
//     {
//         bool swapped = false;

//         for (int i = 0; i < numbers.Length - 1 - pass; i++)
//         {
//             if (numbers[i] > numbers[i + 1])
//             {
//                 int temp = numbers[i];
//                 numbers[i] = numbers[i + 1];
//                 numbers[i + 1] = temp;
//                 swapped = true;
//             }
//         }

//         if (!swapped)
//         {
//             break;
//         }
//     }
// }
// int[] bubbleSorted = CopyArray(numbers);
// BubbleSort(bubbleSorted);

// Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
// Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
// int temp = numbers[i];
// numbers[i] = numbers[i + 1];
// numbers[i + 1] = temp;
// int[] test = { 3, 1, 2 };
// BubbleSort(test);
// Console.WriteLine(string.Join(" ", test));
// void SelectionSort(int[] numbers)
// {
//     for (int i = 0; i < numbers.Length - 1; i++)
//     {
//         int minIndex = i;
//         for (int j = i + 1; j < numbers.Length; j++)
//         {
//             if (numbers[j] < numbers[minIndex])
//             {
//                 minIndex = j;
//             }
//         }
//         int temp = numbers[i];
//         numbers[i] = numbers[minIndex];
//         numbers[minIndex] = temp;
//     }
// }
// int[] numbers = { 7, -2, 5, 7, 0, -2, 9 };
// int[] selectionSorted = CopyArray(numbers);
// SelectionSort(selectionSorted);
// Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
// Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
int count = ReadIntInRange("Количество элементов (0–20): ", 0, 20);
int[] numbers = new int[count];
for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = ReadIntInRange($"Элемент {i}: ", -100, 100);
}
int target = ReadIntInRange("Какое число найти: ", -100, 100);
int indexOriginal = LinearSearch(numbers, target);
int[] bubbleSorted = CopyArray(numbers);
int[] selectionSorted = CopyArray(numbers);
BubbleSort(bubbleSorted);
SelectionSort(selectionSorted);
int indexSortedLinear = LinearSearch(bubbleSorted, target);
int indexSortedBinary = BinarySearchFirst(bubbleSorted, target);
Console.WriteLine(">>> Поиск и сортировка <<<");
Console.WriteLine($"Исходный массив: [{string.Join(" ", numbers)}]");
Console.WriteLine($"Пузырьковая сортировка: [{string.Join(" ", bubbleSorted)}]");
Console.WriteLine($"Сортировка выбором: [{string.Join(" ", selectionSorted)}]");
Console.WriteLine($"Исходный массив после сортировок: [{string.Join(" ", numbers)}]");
PrintSearchResult("Линейный поиск в исходном массиве", indexOriginal);
PrintSearchResult("Линейный поиск в отсортированном массиве", indexSortedLinear);
PrintSearchResult("Двоичный поиск в отсортированном массиве", indexSortedBinary);
int[] descendingSorted = CopyArray(numbers);
BubbleSortDescending(descendingSorted);
Console.WriteLine($"Сортировка по убыванию: [{string.Join(" ", descendingSorted)}]");
int ReadIntInRange(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";
        if (int.TryParse(input, out int value) && value >= min && value <= max)
        {
            return value;
        }
        Console.WriteLine($"Введите целое число от {min} до {max}");
    }
}
void PrintSearchResult(string title, int index)
{
    if (index == -1)
    {
        Console.WriteLine($"{title}: значение не найдено");
    }
    else
    {
        Console.WriteLine($"{title}: первый индекс {index}");
    }
}
int[] CopyArray(int[] numbers)
{
    int[] copy = new int[numbers.Length];
    for (int i = 0; i < numbers.Length; i++)
    {
        copy[i] = numbers[i];
    }
    return copy;
}
int LinearSearch(int[] numbers, int target)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] == target)
        {
            return i;
        }
    }
    return -1;
}
int BinarySearchFirst(int[] numbers, int target)
{
    int left = 0;
    int right = numbers.Length - 1;
    int result = -1;
    while (left <= right)
    {
        int middle = left + (right - left) / 2;
        if (numbers[middle] == target)
        {
            result = middle;
            right = middle - 1;
        }
        else if (numbers[middle] < target)
        {
            left = middle + 1;
        }
        else
        {
            right = middle - 1;
        }
    }
    return result;
}
void BubbleSort(int[] numbers)
{
    for (int pass = 0; pass < numbers.Length - 1; pass++)
    {
        bool swapped = false;
        for (int i = 0; i < numbers.Length - 1 - pass; i++)
        {
            if (numbers[i] > numbers[i + 1])
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
                swapped = true;
            }
        }
        if (!swapped)
        {
            break;
        }
    }
}
void SelectionSort(int[] numbers)
{
    for (int i = 0; i < numbers.Length - 1; i++)
    {
        int minIndex = i;
        for (int j = i + 1; j < numbers.Length; j++)
        {
            if (numbers[j] < numbers[minIndex])
            {
                minIndex = j;
            }
        }

        int temp = numbers[i];
        numbers[i] = numbers[minIndex];
        numbers[minIndex] = temp;
    }
}
void BubbleSortDescending(int[] numbers)
{
    for (int pass = 0; pass < numbers.Length - 1; pass++)
    {
        bool swapped = false;
        for (int i = 0; i < numbers.Length - 1 - pass; i++)
        {
            if (numbers[i] < numbers[i + 1])
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
                swapped = true;
            }
        }
        if (!swapped)
        {
            break;
        }
    }
}

