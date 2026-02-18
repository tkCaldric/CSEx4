namespace Training.Codes.ItemD
{
    public struct Dimension
    {
        private int width;
        private int length;
        private int height;

        public Dimension(int width, int length, int height)
        {
            this.width = width;
            this.length = length;
            this.height = height;
        }

        public static implicit operator Dimension(int[] value)
        {
            if (value == null || value.Length != 3)
            {
                throw new ArgumentException("Dimension requires exactly 3 values.");
            }

            return new Dimension(value[0], value[1], value[2]);
        }

        public static implicit operator int(Dimension d)
        {
            return d.width * d.length;
        }

        public override string ToString()
        {
            return (width * length).ToString();
        }
    }
}
