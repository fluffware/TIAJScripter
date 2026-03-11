using Siemens.Engineering.SW.Blocks;
using System.Xml;

namespace TIAJScripter.OpenessExt
{
    public static class PlcBlockGroupExt
    {
        public static void ImportXML(this PlcBlockGroup group, XmlDocument xml)
        {
             TIAutils.ImportPlcBlockXML(xml, group);
        }
    }
}
