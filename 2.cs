namespace _2
{
    class ExampleOperation
    {
        public void add(double x, double y)
        {
            Console.WriteLine($"{x} + {y} = {x + y}");
        }
        public void sub(double x, double y)
        {
            Console.WriteLine($"{x} - {y} = {x - y}");
        }
        public void mult(double x, double y)
        {
            Console.WriteLine($"{x} * {y} = {x * y}");
        }
        public void div(double x, double y)
        {
            Console.WriteLine($"{x} / {y} = {x / y}");
        }
    }
    public delegate void Calculator(double x, double y);
    internal class Program
    {
        static void Main(string[] args)
        {
            ExampleOperation oper = new ExampleOperation();
            Calculator add= new Calculator(oper.add);
            add += oper.sub;
            add += oper.mult;
            add += oper.div;
            add(40, 20);
            Console.ReadLine();
        }
    }
}
