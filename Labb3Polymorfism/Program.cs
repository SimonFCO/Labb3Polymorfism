namespace Labb3Polymorfism
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Geometry> geometryList = new List<Geometry>();
            geometryList.Add(new Circle());
            geometryList.Add(new Square());
            geometryList.Add(new Rectangle());

            // Loops through each object reference and outputs what shape it is and what area it has
            foreach (var shape in geometryList)
            {
                Console.WriteLine($"Arean av {shape.GetType().Name} är: {shape.Area()}");
            }
        }
    }
}
