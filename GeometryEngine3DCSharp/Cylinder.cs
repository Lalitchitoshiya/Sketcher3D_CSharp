using GeometryEngine3D.Core;
using System; // Add this using directive for System.Math
namespace GeometryEngine3D.Shapes

{
    public class Cylinder : Shape
    {
        private double radius, height;

        public Cylinder(string name, double r, double h)
            : base("Cylinder", name)
        {
            radius = r;
            height = h;
        }

        protected override void Build()
        {
            int segments = 72;
            double dTheta = 2 * Math.PI / segments; // Use System.Math.PI

            for (int i = 0; i < segments; i++)
            {
                double t = i * dTheta;
                triangulation.AddPoint(
                    new Point(radius * Math.Cos(t), // Use System.Math.Cos
                              radius * Math.Sin(t), // Use System.Math.Sin
                              0));
            }
        }
    }
}
