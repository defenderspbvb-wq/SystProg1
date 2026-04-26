// ДЗ 1.1. Вызвать из библиотеки user32.dll функцию MessageBox в которую надо передать ваше ФИО.

using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    static void Main()
    {
        MessageBox(IntPtr.Zero, "Ястребов Алексей Игоревич", "СИСТЕМНОЕ ПРОГРАММИРОВАНИЕ!", 0);
    }
}

