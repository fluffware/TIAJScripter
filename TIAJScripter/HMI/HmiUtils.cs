using Jint.Native;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TIAJScripter.HMI
{
    internal class ULintObj
    {
        public ULintObj(ulong value) => this.value = value;
        public ulong value;
    }

    internal class LintObj
    {
        public LintObj(ulong value) => this.value = value;
        public ulong value;
    }

    internal class HmiUtils
    {
        public delegate System.Drawing.Color ColorDelegate(object[] value);
        static public readonly ColorDelegate ColorFunc = Color;
        public static System.Drawing.Color Color(object[] value)
        {
            if (value is Object[] obj_array)
            {
                Int32 a = 255;
                Int32 r;
                Int32 g;
                Int32 b;
                if (obj_array.Count() == 3)
                {
                    try
                    {
                        r = System.Convert.ToInt32(obj_array[0]);
                        g = System.Convert.ToInt32(obj_array[1]);
                        b = System.Convert.ToInt32(obj_array[2]);

                    }
                    catch
                    {
                        throw new Exception("Color arrays may only contain integers");
                    }
                }
                else if (obj_array.Count() == 4)
                {
                    try
                    {
                        a = System.Convert.ToInt32(obj_array[0]);
                        r = System.Convert.ToInt32(obj_array[1]);
                        g = System.Convert.ToInt32(obj_array[2]);
                        b = System.Convert.ToInt32(obj_array[3]);
                    }
                    catch
                    {
                        throw new Exception("Color arrays may only contain integers");
                    }
                }
                else
                {
                    throw new Exception("Color arrays must be of length 3 or 4");
                }
                return System.Drawing.Color.FromArgb(a, r, g, b);

            }
            else
            {
                throw new Exception("Argument must be an integer array");
            }
        }

        public delegate Object UlintDelegate(ulong value);
        
        public static Object Ulint(ulong value)
        {
            return new ULintObj(value);
        }

        public delegate Object LintDelegate(ulong value);

        public static Object Lint(ulong value)
        {
            return new LintObj(value);
        }
    }
}
