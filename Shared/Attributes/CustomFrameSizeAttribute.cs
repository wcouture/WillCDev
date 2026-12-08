using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CustomFrameSizeAttribute : Attribute
    {
        public int Width { get; set; } = -1;
        public int Height { get; set; } = -1;

        public CustomFrameSizeAttribute(int width, int height)
        {
            Width = width;
            Height = height;
        }
    }
}
