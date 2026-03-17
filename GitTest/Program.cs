using GitTest;

int x = 3;
int y = 4;
var r=Test.sumation(ref x, ref y,out int v);
Console.WriteLine($"The sum of {x} and {y} is {r}\n v is {v}");
Console.WriteLine("---------------------------------------");
test2.swap(ref x, ref y);
Console.WriteLine($"After swap x is {x} and y is {y}");
Console.WriteLine("---------------------------------------");
var list = test3.getRandomList();
foreach(var i in list)
{
    Console.WriteLine(i);
}
