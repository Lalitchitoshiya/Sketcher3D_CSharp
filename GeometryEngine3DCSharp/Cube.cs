//using GeometryEngine3D.Core;
using GeometryEngine3D.MathUtils;

namespace GeometryEngine3D.Shapes
{
    public class Cube : Shape
    {
        private double side;

        public Cube(string name, double side)
            : base("Cube", name)
        {
            this.side = side;
        }

        protected override void Build()
        {
            double x = 0, y = 0, z = 0;

            int p0 = triangulation.AddPoint(new Point(x, y, z));
            int p1 = triangulation.AddPoint(new Point(x + side, y, z));
            int p2 = triangulation.AddPoint(new Point(x + side, y + side, z));
            int p3 = triangulation.AddPoint(new Point(x, y + side, z));

            triangulation.AddTriangle(p0, p1, p2);
            triangulation.AddTriangle(p0, p2, p3);
        }
    }
}
