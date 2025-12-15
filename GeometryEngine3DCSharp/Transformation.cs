using System.Collections.Generic;
using GeometryEngine3D.Core;
using GeometryEngine3D.MathUtils;

namespace GeometryEngine3D.Transform
{
    public static class Transformation
    {
        public static void Translate(List<Point> points, double tx, double ty, double tz)
        {
            foreach (var p in points)
            {
                p.X += tx;
                p.Y += ty;
                p.Z += tz;
            }
        }
    }
}
