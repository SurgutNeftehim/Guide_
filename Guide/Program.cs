using System.Diagnostics;

foreach (var arg in args)
{
    Console.WriteLine("Arg via foreach: {0}", arg);
}
PrintFormattedPrintf();
ShowEnviromentDetails();
GetUserData();
DefaultConsoleWriteLine();
Console.ReadLine();
return 0;


static void ShowEnviromentDetails()
{
    Console.WriteLine("Environment Details:");
    Console.WriteLine("OS Version: {0}", Environment.OSVersion);
    Console.WriteLine("Machine Name: {0}", Environment.MachineName);
    Console.WriteLine("User Name: {0}", Environment.UserName);
    Console.WriteLine("Current Directory: {0}", Environment.CurrentDirectory);
    Console.WriteLine("Processor Count: {0}", Environment.ProcessorCount);
    Console.WriteLine("System Directory: {0}", Environment.SystemDirectory);
}

static void GetUserData()
{
    Console.Beep();
    Console.Write("Please enter your name: "); 
    string userName = Console.ReadLine();
    Console.Write("Please enter your age: ");  
    string userAge = Console.ReadLine();
    ConsoleColor prevColor = Console.ForegroundColor;   
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Hello {0}! You are {1} years old.", userName, userAge);
    Console.ForegroundColor = prevColor;
}

static void PrintFormattedPrintf() 
{
    Console.WriteLine("{0}, {0}", 10);
    Console.WriteLine("{1} {0} {2}", 0, 1, 2);
}

static void DefaultConsoleWriteLine() 
{
    int a = default;
    Console.WriteLine(a);
}