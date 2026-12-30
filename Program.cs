namespace _20261230_DelegatesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArithmeticOp op1 = null;

            op1 = Add;

            // op1 = Add2;    // !!! Контроль типів

            int arg1 = 10;
            int arg2 = 20;

            int result = op1(arg1, arg2);

            Console.WriteLine("Add({0}, {1}) = {2}", arg1, arg2, result);

            Console.WriteLine();


            #region PUBLISHER / SUBSCRIBER DEMO

            Publisher p1 = new Publisher(5);
            p1.Run();

            Console.WriteLine("---------------------------------------------------");

            //p1.Subscribe(NewIterationHandler);
            p1.NewIterationEvent += NewIterationHandler;
            p1.Run();

            Console.WriteLine("---------------------------------------------------");

            //p1.Subscribe(NewIterationHandler2);
            p1.NewIterationEvent += NewIterationHandler2;
            p1.Run();

            Console.WriteLine("---------------------------------------------------");

            //p1.Subscribe(NewIterationHandler3);
            p1.NewIterationEvent += NewIterationHandler3;
            p1.Run();

            Console.WriteLine("---------------------------------------------------");

            //p1.Subscribe(NewIterationHandler);
            p1.NewIterationEvent += NewIterationHandler;
            p1.Run();

            Console.WriteLine("---------------------------------------------------");

            //p1.UnSubscribe(NewIterationHandler2);
            p1.NewIterationEvent -= NewIterationHandler2;
            p1.Run();

            Console.WriteLine("---------------------------------------------------");

            //p1.UnSubscribe(NewIterationHandler);
            p1.NewIterationEvent -= NewIterationHandler;
            p1.Run();

            #endregion

        }

        public static void NewIterationHandler(int iterationNumber)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\tNewIterationHandler(): New iteration: {0}", iterationNumber);
        }

        public static void NewIterationHandler2(int iterationNumber)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\t\tNewIterationHandler2(): New iteration: {0}", iterationNumber);
        }

        public static void NewIterationHandler3(int iterationNumber)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t\t\tNewIterationHandler3(): New iteration: {0}", iterationNumber);
        }

        public static int Add(int x, int y)
        {
            return x + y;
        }

        public static double Add2(double x, double y)
        {
            return x + y;
        }
    }
}
