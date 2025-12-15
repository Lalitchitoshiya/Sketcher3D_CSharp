using GeometryEngine3D.Core;

namespace GeometryEngine3D.Core
{
    public abstract class Shape
    {
        public string Type { get; }
        public string Name { get; }

        protected Triangulation triangulation = new();

        protected Shape(string type, string name)
        {
            Type = type;
            Name = name;
            Build();
        }

        protected abstract void Build();
    }
}
