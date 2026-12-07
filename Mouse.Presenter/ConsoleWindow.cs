using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Mouse.Presenter
{
    internal static class ConsoleWindow
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        /// <summary>
        /// Выделяет консольное окно для текущего процесса.
        /// </summary>
        /// <returns>
        /// true, если консоль была успешно выделена; иначе false.
        /// </returns>
        private static extern bool AllocConsole();

        /// <summary>
        /// Выделяет и отображает консольное окно, а также настраивает потоки ввода и вывода.
        /// </summary>
        public static void Show()
        {
            AllocConsole();

            Console.SetOut(
                new StreamWriter(Console.OpenStandardOutput())
                {
                    AutoFlush = true
                });

            Console.SetError(
                new StreamWriter(Console.OpenStandardError())
                {
                    AutoFlush = true
                });

            Console.SetIn(
                new StreamReader(Console.OpenStandardInput()));
        }
    }
}
