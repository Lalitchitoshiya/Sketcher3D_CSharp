using System.Collections.Generic;
using GeometryEngine3D.Math;

namespace GeometryEngine3D.Core
{
    public class Triangulation
    {
        private List<Point> points = new();
        private List<Triangle> triangles = new();
        private Dictionary<Point, int> pointIndex = new();

        public int AddPoint(Point p)
        {
            if (pointIndex.ContainsKey(p))
                return pointIndex[p];

            int index = points.Count;
            points.Add(p);
            pointIndex[p] = index;
            return index;
        }

        public void AddTriangle(int a, int b, int c)
        {
            triangles.Add(new Triangle(a, b, c));
        }

        public List<float> GetOpenGLVertices()
        {
            var data = new List<float>();

            foreach (var t in triangles)
            {
                AddPointData(data, points[t.A]);
                AddPointData(data, points[t.B]);
                AddPointData(data, points[t.C]);
            }
            return data;
        }

        private void AddPointData(List<float> list, Point p)
        {
            list.Add((float)p.X);
            list.Add((float)p.Y);
            list.Add((float)p.Z);
        }
    }
}
