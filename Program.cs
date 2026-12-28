using System;
using StudyTasks;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        StudyTask task = TaskRegistry.Instance.Create("ЛР3 з C#");
        Console.WriteLine(task);
        task.Complete(); Console.WriteLine(task);
        task.Submit();   Console.WriteLine(task);
        task.Check();    Console.WriteLine(task);
        task.Submit();   Console.WriteLine(task);
        task.Check();    Console.WriteLine(task);

        StudyTask late = TaskRegistry.Instance.Create("Домашня робота");
        late.Expire();   Console.WriteLine(late);
        try { late.Submit(); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
    }
}
