namespace Yilan_Oyunu
{

    class App
    {
        public static void Main()
        {
            Console.CursorVisible = false;




            int x = 40, y = 12;

            char ch = ' ';


            int x1 = x, y1 = y;
            int x2 = x - 1, y2 = y;
            int x3 = x - 2, y3 = y;
            int x4 = x - 3, y4 = y;
            int x5 = x - 4, y5 = y;
            Console.SetCursorPosition(x1, y1);
            Console.Write("0");
            Console.SetCursorPosition(x2, y2);
            Console.Write("*");
            Console.SetCursorPosition(x3, y3);
            Console.Write("*");
            Console.SetCursorPosition(x4, y4);
            Console.Write("*");
            Console.SetCursorPosition(x5, y5);
            Console.Write("*");

            char yon = 'd';

            while (true)
            {
                ch = Console.ReadKey(true).KeyChar;
                if (ch == 'd' && yon == 'a' || ch == 'a' && yon == 'd' || ch == 'w' && yon == 's' || ch == 's' && yon == 'w')
                {
                    continue;
                }

                if (ch == 'd')
                {
                    x5 = x4;
                    x4 = x3;
                    x3 = x2;
                    x2 = x1;
                    x1++;
                    y5 = y4;
                    y4 = y3;
                    y3 = y2;
                    y2 = y1;

                }
                if (ch == 'a')
                {
                    x5 = x4;
                    x4 = x3;
                    x3 = x2;
                    x2 = x1;
                    x1--;
                    y5 = y4;
                    y4 = y3;
                    y3 = y2;
                    y2 = y1;

                }
                if (ch == 'w')
                {
                    y5 = y4;
                    y4 = y3;
                    y3 = y2;
                    y2 = y1;
                    y1--;
                    x5 = x4;
                    x4 = x3;
                    x3 = x2;
                    x2 = x1;


                }
                if (ch == 's')
                {
                    y5 = y4;
                    y4 = y3;
                    y3 = y2;
                    y2 = y1;
                    y1++;
                    x5 = x4;
                    x4 = x3;
                    x3 = x2;
                    x2 = x1;

                }
                yon = ch;

                int genislik = Console.WindowWidth;
                int yukseklik = Console.WindowHeight;


                if (x1 >= genislik)
                {
                    x1 = 0;
                }
                else if (x1 < 0)
                {
                    x1 = genislik - 1;
                }


                if (y1 >= yukseklik)
                {
                    y1 = 0;
                }
                else if (y1 < 0)
                {
                    y1 = yukseklik - 1;
                }





                Console.Clear();
                Console.SetCursorPosition(x1, y1);
                Console.Write("0");
                Console.SetCursorPosition(x2, y2);
                Console.Write("*");
                Console.SetCursorPosition(x3, y3);
                Console.Write("*");
                Console.SetCursorPosition(x4, y4);
                Console.Write("*");
                Console.SetCursorPosition(x5, y5);
                Console.Write("*");
                if (x1 == x2 && y1 == y2 || x1 == x3 && y1 == y3 || x1 == x4 && y1 == y4 || x1 == x5 && y1 == y5)
                {
                    break;
                }


            }
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("Oyun bitti");

        }
    }
}