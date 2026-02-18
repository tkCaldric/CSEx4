namespace Training.Codes.ItemC
{
    public partial class Circle
    {
        private double radius;
        private Point center;

        public Circle(int x, int y, double radius)
        {
            this.center = new Point(x, y);
            this.radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * radius * radius;
        }

        public double GetCircumference()
        {
            return 2 * Math.PI * radius;
        }

        public override string ToString()
        {
            return "Circle[center=" + center.ToString() + "; radius=" + radius + "]";
        }
    }
}
