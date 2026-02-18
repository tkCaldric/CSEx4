namespace Training.Codes.ItemC
{
    public partial class Circle
    {
        private double error;

        public Circle(int x, int y, double radius, double error)
        {
            this.center = new Point(x, y);
            this.radius = radius;
            this.error = error;
        }

        public double GetVolume()
        {
            double volume = (4.0 / 3.0) * Math.PI * radius * radius * radius;
            return volume - error;
        }
    }
}
