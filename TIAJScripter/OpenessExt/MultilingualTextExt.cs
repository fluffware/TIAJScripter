using Siemens.Engineering;
using System;
using System.Globalization;
using static System.Net.Mime.MediaTypeNames;
using System.Text.RegularExpressions;

namespace TIAJScripter.OpenessExt
{
    public static class MultilingualTextExt
    {
        static readonly Regex body_pattern = new Regex(@"<body><p>(.*)</p></body>");
       
        static Project getProject(IEngineeringObject item)
        {
            while(item != null)
            {
                if (item is Project proj) return proj;
                item = item.Parent;
            }
            return null;
        }
        public static string Plain(this MultilingualText self, string culture)
        {

            Project proj = getProject(self);
            if (proj == null) throw new Exception("No project active");
            var lang = proj.LanguageSettings.Languages.Find(new CultureInfo(culture));
            var item = self.Items.Find(lang);
            if (item == null) return "<No text> ";
            var text = item.Text;
            var match = body_pattern.Match(text);
            if (match.Success)
            {
                text = match.Groups[1].Value;
            }
;            return text;
        }

        public static void SetPlain(this MultilingualText self, string culture, string value)
        {
            Project proj = getProject(self);
            if (proj == null) throw new Exception("No project active");
            var lang = proj.LanguageSettings.Languages.Find(new CultureInfo(culture));
            var item = self.Items.Find(lang);
            if (item == null) return;
            self.Items.Find(lang).Text = "<body><p>"+value+"</p><body>";
        }
    }
}
