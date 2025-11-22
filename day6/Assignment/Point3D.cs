using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class Point3D
    {
        #region Properties
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        #endregion

        #region Constructor
        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        #endregion

        #region Method
        public override string ToString()
        {
            return $"Point Coordinates: ({X}, {Y}, {Z})";
        }
        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Point3D p = (Point3D)obj;
            return (X == p.X) && (Y == p.Y) && (Z == p.Z);
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y, Z);
        }
        public static bool operator ==(Point3D p1, Point3D p2)
        {
            if (ReferenceEquals(p1, p2))
                return true;
            if (p1 is null || p2 is null)
                return false;
            return p1.Equals(p2);
        }
        public static bool operator !=(Point3D p1, Point3D p2)
        {
            return !(p1 == p2);
        }
        public int CompareTo(Point3D other)
        {
            int xCompare = X.CompareTo(other.X);
            if (xCompare != 0) return xCompare;
            return Y.CompareTo(other.Y);
        }
        public object Clone()
        {
            return new Point3D(X, Y, Z);
        }
        #endregion
    }
}
