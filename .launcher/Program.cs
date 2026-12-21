
using System.Collections;
using System.Diagnostics;
class Program
{
    static void Main()
    {
        Console.Write("===Mint Bomber Launcher===\n| 1.Launch\n| 2. Close\n|\n===Mint Bomber Launcher===\nСделайте выбор:  ");
        int num = 0;
        num = int.Parse(Console.ReadLine());
        switch (num)
        {
            case 1:
                Process.Start("cmd", "/c cd UI && UI.exe").WaitForExit();
                break;
            case 2:
                break;
            default:
                break;
        }
        Environment.Exit(0);
    }
}

