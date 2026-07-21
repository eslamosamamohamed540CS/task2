LinkedList<int> list = new LinkedList<int>();
Console.WriteLine("enter the number in the list");
int number1 = Convert.ToInt32(Console.ReadLine());
list.AddFirst(number1);
int number2 = Convert.ToInt32(Console.ReadLine());
list.AddLast(number2);
int number3 = Convert.ToInt32(Console.ReadLine());
list.AddLast(number3);
int number4 = Convert.ToInt32(Console.ReadLine());
list.AddLast(number4);
int number5 = Convert.ToInt32(Console.ReadLine());
list.AddLast(number5);
Console.WriteLine($"the numbers in list are:{number1}-{number2}-{number3}-{number4}-{number5}");
if (number1 > number2 && number1 > number3 && number1 > number4 && number1 > number5)
{
    Console.WriteLine("the maximum number is:" + number1);
}
else if (number2 > number1 && number2 > number3 && number2 > number4 && number2 > number5)
{
    Console.WriteLine("the maximum number is:" + number2);
}
 else if (number3 > number1 && number3 > number2 && number3 > number4 && number3 > number5)
{
    Console.WriteLine("the maximum number is:" + number3);
}
 else if (number4 > number1 && number4 > number2 && number4 > number3 && number4 > number5)
{
    Console.WriteLine("the maximum number is:" + number4);
}
 else if (number5 > number1 && number5 > number2 && number5 > number3 && number5 > number4)
{
    Console.WriteLine("the maximum number is:" + number5);
}
else
{
    Console.WriteLine("no maximum number");
}
if (number1 < number2 && number1 < number3 && number1 < number4 && number1 < number5)
{
    Console.WriteLine("the minimum number is:" + number1);
}
else if (number2 < number1 && number2 < number3 && number2 < number4 && number2 < number5)
{
    Console.WriteLine("the minimum number is:" + number2);
}
else if (number3 < number1 && number3 < number2 && number3 < number4 && number3 < number5)
{
    Console.WriteLine("the minimum number is:" + number3);
}
else if (number4 < number1 && number4 < number2 && number4 < number3 && number4 < number5)
{
    Console.WriteLine("the minimum number is:" + number4);
}
else if (number5 < number1 && number5 < number2 && number5 < number3 && number5 < number4)
{
    Console.WriteLine("the minimum number is:" + number5);
}
else
{
    Console.WriteLine("no minimum number");
}
int sum = number1 + number2 + number3 + number4 + number5;
int mean = sum / list.Count;
Console.WriteLine("the mean:"+ mean);
bool found = false;
int num = Convert.ToInt32(Console.ReadLine());
LinkedListNode<int> current = list.First;
while (current != null)
{
    if (current.Value == num)
    {
        found = true;
        break;
    }
    current = current.Next;
}
if (found)
{
    Console.WriteLine("the number is found");
}
else
{
    Console.WriteLine("the number is not found");
}
list.Clear();
Console.WriteLine("the list fully cleared");
Console.WriteLine("goodbye");
return;




