namespace GeometryEngine3D.Core
{
    public class Triangle
    {
        public int A, B, C;
        public Point Normal;

        public Triangle(int a, int b, int c)
        {
            A = a; B = b; C = c;
        }
    }
}
