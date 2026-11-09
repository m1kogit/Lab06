/* Console.WriteLine("Программа запущена.");
System.Console.WriteLine("Найдите этот процесс в Диспечере задач.");
Console.ReadKey(); */

/* using System.Diagnostics;

Process currentProcess = Process.GetCurrentProcess();

System.Console.WriteLine($"PID: {currentProcess.Id}");
System.Console.WriteLine($"Память процессора: {currentProcess.WorkingSet64 / 1024 / 1024}");
System.Console.WriteLine("Нажмите Enter для завершения.");

Console.ReadLine(); */

using System.Diagnostics;

Process currentProcess = Process.GetCurrentProcess();
System.Console.WriteLine($"PID: {currentProcess.Id}");
System.Console.WriteLine("Начинаем вычисления...");
long result = 0;
Stopwatch timer = Stopwatch.StartNew();
while (timer.Elapsed.TotalSeconds < 10)
{
    for (int i = 0; i < 1000000; i++)
    {
        result += i * i;
    }
}
timer.Stop();

System.Console.WriteLine($"Результат: {result}");
System.Console.WriteLine($"Время вычислений: {timer.ElapsedMilliseconds} мс");
System.Console.WriteLine("Нажмите Enter для завершения.");

Console.ReadLine();