using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace GuessGame_Project
{
    static class Ansi
    {
        [DllImport("kernel32.dll")] static extern IntPtr GetStdHandle(int h);
        [DllImport("kernel32.dll")] static extern bool GetConsoleMode(IntPtr h, out uint m);
        [DllImport("kernel32.dll")] static extern bool SetConsoleMode(IntPtr h, uint m);

        public static void Enable()
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (OperatingSystem.IsWindows())
            {
                var h = GetStdHandle(-11);
                if (GetConsoleMode(h, out var mode))
                    SetConsoleMode(h, mode | 0x0004); // ENABLE_VIRTUAL_TERMINAL_PROCESSING
            }
        }

        // گرادیانت عمودی: بالا -> پایین
        static readonly (double r, double g, double b)[] Stops =
        {
            (255, 236, 130),  // طلایی روشن
            (255, 176, 45),   // نارنجی
            (255, 96, 40),    // نارنجی-قرمز
            (196, 28, 62),    // سرخ تیره
        };

        static (double r, double g, double b) Grad(double t)
        {
            double p = Math.Clamp(t, 0, 1) * (Stops.Length - 1);
            int i = Math.Min((int)p, Stops.Length - 2);
            double f = p - i;
            var a = Stops[i];
            var b = Stops[i + 1];
            return (a.r + (b.r - a.r) * f, a.g + (b.g - a.g) * f, a.b + (b.b - a.b) * f);
        }

        static string Rgb(bool fg, double r, double g, double b, double k, double glow = 0)
        {
            double R = r * k + (255 - r * k) * glow;
            double G = g * k + (246 - g * k) * glow;
            double B = b * k + (225 - b * k) * glow;
            return $"\u001b[{(fg ? 38 : 48)};2;{(int)Math.Clamp(R, 0, 255)};{(int)Math.Clamp(G, 0, 255)};{(int)Math.Clamp(B, 0, 255)}m";
        }

        static readonly Regex EscRx = new(@"\G\u001b\[([0-9;]*)m");

        static double Gl(double baseGlow, double shine) => baseGlow + (1 - baseGlow) * shine * 0.8;

        static string Frame(string[] lines, double time, bool burn = false)
        {
            var sb = new StringBuilder();
            double pos = (time * 28) % 140 - 20;   // مکان نوار درخشش

            for (int y = 0; y < lines.Length; y++)
            {
                string line = lines[y];
                double ty = lines.Length > 1 ? (double)y / (lines.Length - 1) : 0;
                int fg = -1, bg = -1, x = 0, i = 0;

                while (i < line.Length)
                {
                    if (line[i] == '\u001b')
                    {
                        var m = EscRx.Match(line, i);
                        if (m.Success)
                        {
                            foreach (var part in m.Groups[1].Value.Split(';'))
                            {
                                if (!int.TryParse(part, out var c)) continue;
                                if (c == 0) { fg = -1; bg = -1; }
                                else if ((c >= 30 && c <= 37) || c == 90) fg = c;
                                else if (c >= 40 && c <= 47) bg = c;
                            }
                            i += m.Length;
                            continue;
                        }
                    }

                    char ch = line[i++];
                    double s, flick;
                    if (burn)
                    {
                        // شعله: لکه‌های روشن که بالا می‌روند و می‌رقصند
                        double n = Math.Sin(x * 0.35 - time * 6 + y * 0.9) * Math.Sin(x * 0.17 + time * 4.3 - y * 0.5);
                        s = Math.Max(0, n) * 0.5;
                        flick = Math.Sin(time * 5 + x * 0.3 - y * 1.2) * 0.12;
                    }
                    else
                    {
                        double d = (x + y * 1.5) - pos;
                        s = Math.Exp(-d * d / 60.0);
                        flick = Math.Sin(time * 3 + x * 0.25) * 0.06;
                    }
                    var (r, g, b) = Grad(ty + flick);

                    string F = fg switch
                    {
                        33 => Rgb(true, r, g, b, 1.12, Gl(0, s)),
                        31 => Rgb(true, r, g, b, 0.72, Gl(0, s)),
                        37 => Rgb(true, r, g, b, 1.0, Gl(0.75, s)),
                        90 => Rgb(true, r, g, b, 0.42, Gl(0, s)),
                        _ => "\u001b[39m"
                    };
                    string B = bg switch
                    {
                        41 => Rgb(false, r, g, b, 0.62, Gl(0, s)),
                        43 => Rgb(false, r, g, b, 1.0, Gl(0, s)),
                        47 => Rgb(false, r, g, b, 1.0, Gl(0.75, s)),
                        _ => "\u001b[49m"
                    };

                    sb.Append(F).Append(B).Append(ch);
                    x++;
                }
                sb.Append("\u001b[0m");
                if (y < lines.Length - 1) sb.Append("\r\n");
            }
            return sb.ToString();
        }

        public static void Animate(string art, int fps = 30, double seconds = 0)
        {
            Enable();
            var lines = art.Split("\r\n");

            Console.CursorVisible = false;
            Console.Write(new string('\n', lines.Length));   // جا باز می‌کنیم تا کنسول اسکرول نکنه
            int top = Math.Max(0, Console.CursorTop - lines.Length);

            var sw = Stopwatch.StartNew();
            try
            {
                while (!Console.KeyAvailable && (seconds <= 0 || sw.Elapsed.TotalSeconds < seconds))
                {
                    Console.SetCursorPosition(0, top);
                    Console.Write(Frame(lines, sw.Elapsed.TotalSeconds));
                    Thread.Sleep(1000 / fps);
                }
                if (Console.KeyAvailable) Console.ReadKey(true);
            }
            finally
            {
                Console.CursorVisible = true;
                Console.Write("\u001b[0m");
                Console.SetCursorPosition(0, Math.Min(top + lines.Length, Console.BufferHeight - 1));
            }
        }
        //static Thread? _banner;
        //static volatile bool _run;

        //public static void StartBanner(string art, int fps = 20)
        //{
        //    Enable();
        //    var lines = art.Split("\r\n");
        //    int h = lines.Length;

        //    Console.Clear();
        //    Console.CursorVisible = true;

        //    // فقط زیر طرح اسکرول شود
        //    Console.Write($"\u001b[{h + 2};{Console.WindowHeight}r");
        //    Console.Write($"\u001b[{h + 2};1H");

        //    _run = true;
        //    _banner = new Thread(() =>
        //    {
        //        var sw = Stopwatch.StartNew();
        //        while (_run)
        //        {
        //            // ذخیره مکان‌نما، رفتن به بالا، کشیدن طرح، برگشت به جای قبلی
        //            Console.Write("\u001b7\u001b[1;1H" + Frame(lines, sw.Elapsed.TotalSeconds, true) + "\u001b8");
        //            Thread.Sleep(1000 / fps);
        //        }
        //    })
        //    { IsBackground = true };
        //    _banner.Start();
        //}

        //public static void StopBanner()
        //{
        //    _run = false;
        //    _banner?.Join();
        //    Console.Write("\u001b[r\u001b[0m");
        //}
    }
}