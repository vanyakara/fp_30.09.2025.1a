namespace _30._09._2025._1a
{
    class ExampleOperation
    {
        public delegate void numb(double x, double y);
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
    internal class Program
    {
        static void Main(string[] args)
        {
            ExampleOperation oper = new ExampleOperation();
            ExampleOperation.numb add = new ExampleOperation.numb(oper.add);
            ExampleOperation.numb sub = new ExampleOperation.numb(oper.sub);
            ExampleOperation.numb mult = new ExampleOperation.numb(oper.mult);
            ExampleOperation.numb div = new ExampleOperation.numb(oper.div);
            add(40, 20);
            sub(40, 20);
            mult(20, 2);
            div(20, 2);
            Console.ReadLine();
        }
    }
}
