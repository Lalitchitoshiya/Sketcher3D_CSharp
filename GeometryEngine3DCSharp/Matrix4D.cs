using System;

namespace GeometryEngine3D.Math
{
    public class Matrix4D
    {
        public double[,] M = new double[4, 4];

        public static Matrix4D Translation(double tx, double ty, double tz)
        {
            var m = Identity();
            m.M[0, 3] = tx;
            m.M[1, 3] = ty;
            m.M[2, 3] = tz;
            return m;
        }

        public static Matrix4D Identity()
        {
            var m = new Matrix4D();
            for (int i = 0; i < 4; i++)
                m.M[i, i] = 1;
            return m;
        }
    }
}
