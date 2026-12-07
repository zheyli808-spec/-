using Doog.WinForms;
using Mouse.Bootstrapper;
using Mouse.ConsoleApp;
using Mouse.Shared;
using System;
using System.Windows.Forms;
using System.Text;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace Mouse.Presenter
{
    internal static class Program
    {
        [DllImport("kernel32.dll")]
        /// <summary>
        /// Выделяет консольное окно для текущего процесса.
        /// </summary>
        /// <returns>true, если консоль успешно выделена; иначе false.</returns>
        private static extern bool AllocConsole();

        [DllImport("kernel32.dll", SetLastError = true,
        CharSet = CharSet.Auto)]


        /// <summary>
        /// Открывает указанный файл или устройство и возвращает его дескриптор.
        /// </summary>
        /// <param name="fileName">Имя файла или устройства, которое необходимо открыть.</param>
        /// <param name="desiredAccess">Права доступа к открытому объекту.</param>
        /// <param name="shareMode">Режим совместного доступа к объекту.</param>
        /// <param name="securityAttributes">Атрибуты безопасности объекта.</param>
        /// <param name="creationDisposition">Способ открытия или создания объекта.</param>
        /// <param name="flagsAndAttributes">Флаги и атрибуты открываемого объекта.</param>
        /// <param name="templateFile">Дескриптор шаблона файла.</param>
        /// <returns>Дескриптор открытого файла или устройства.</returns>
       private static extern SafeFileHandle CreateFile(
          string fileName,
          uint desiredAccess,
          uint shareMode,
          IntPtr securityAttributes,
          uint creationDisposition,
          uint flagsAndAttributes,
          IntPtr templateFile);

        /// <summary>
        /// Запускает приложение и выбирает консольное или графическое представление
        /// в зависимости от аргументов командной строки.
        /// </summary>
        /// <param name="args">Аргументы командной строки, переданные приложению.</param>
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationBootstrapper bootstrapper = new ApplicationBootstrapper();

            IView view;

            if (args.Length > 0 && args[0] == "--console")
            {
                AllocConsole();

                SafeFileHandle outputHandle = CreateFile(
                    "CONOUT$", 0x40000000, 0x00000002,
                    IntPtr.Zero, 3, 0, IntPtr.Zero);

                SafeFileHandle inputHandle = CreateFile(
                    "CONIN$", 0x80000000, 0x00000001,
                    IntPtr.Zero, 3, 0, IntPtr.Zero);

                Console.SetOut(new StreamWriter(
                    new FileStream(outputHandle, FileAccess.Write),
                    new UTF8Encoding(false))
                {
                    AutoFlush = true
                });

                Console.SetIn(new StreamReader(
                    new FileStream(inputHandle, FileAccess.Read),
                    Encoding.UTF8));

                Console.OutputEncoding = Encoding.UTF8;
                Console.InputEncoding = Encoding.UTF8;

                view = new ConsoleView();
            }
            else
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                view = new Form1();
            }

            var model = bootstrapper.CreateModel();

            Presenter presenter = new Presenter(view, model);

            presenter.Initialize();

            if (view is Form1 form)
            {
                Application.Run(form);
            }
            else
            {
                ((ConsoleView)view).Run();
            }
        }
    }
}