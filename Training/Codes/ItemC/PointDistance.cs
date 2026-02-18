using System;

namespace Training.Codes.ItemC
{
    public partial struct Point
    {
        public Point()
        {
            x = 0;
            y = 0;
        }

        public double ComputeDistance()
        {
            return Math.Sqrt((x * x) + (y * y));
        }
    }
}
