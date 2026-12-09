using System;
using System.Collections;
using System.Drawing;
using System.IO;
using System.Reflection;

internal static class TestWikipedia
{
    private static int Main(string[] args)
    {
        string pluginPath = args[0];
        string title = args.Length > 1 ? args[1] : "Berlin";
        string language = args.Length > 2 ? args[2] : "German";
        string mediaPortalPath = Path.GetDirectoryName(pluginPath);
        string mpRoot = Environment.GetEnvironmentVariable("MP_ROOT");
        if (!string.IsNullOrEmpty(mpRoot))
        {
            mediaPortalPath = mpRoot;
        }

        AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs eventArgs)
        {
            string name = new AssemblyName(eventArgs.Name).Name + ".dll";
            string candidate = Path.Combine(mediaPortalPath, name);
            if (File.Exists(candidate))
            {
                return Assembly.LoadFrom(candidate);
            }
            candidate = Path.Combine(mediaPortalPath, "plugins", "Windows", name);
            if (File.Exists(candidate))
            {
                return Assembly.LoadFrom(candidate);
            }
            return null;
        };

        Assembly plugin = Assembly.LoadFrom(pluginPath);
        Type windowType = plugin.GetType("Wikipedia.GUIWikipedia", false);
        Console.WriteLine("WINDOW TYPE: " + (windowType == null ? "missing" : windowType.FullName));
        if (title.StartsWith("image:", StringComparison.OrdinalIgnoreCase))
        {
            string imageName = title.Substring("image:".Length);
            Type imageType = plugin.GetType("Wikipedia.WikipediaImage", true);
            object image = Activator.CreateInstance(imageType, new object[] { imageName, language });
            string file = (string)imageType.GetMethod("GetImageFilename").Invoke(image, null);
            Console.WriteLine("IMAGE NAME: " + imageName);
            Console.WriteLine("IMAGE FILE: " + file);
            using (Image bitmap = Image.FromFile(file))
            {
                Console.WriteLine("IMAGE SIZE: " + bitmap.Width + "x" + bitmap.Height);
            }
            return 0;
        }

        Type articleType = plugin.GetType("Wikipedia.WikipediaArticle", true);
        if (title.StartsWith("caption:", StringComparison.OrdinalIgnoreCase))
        {
            MethodInfo clean = articleType.GetMethod("CleanDescription",
                BindingFlags.NonPublic | BindingFlags.Static);
            string caption = (string)clean.Invoke(null, new object[] { title.Substring("caption:".Length) });
            Console.WriteLine("CAPTION: " + caption);
            return caption.EndsWith(")", StringComparison.Ordinal) ? 0 : 1;
        }
        object article = Activator.CreateInstance(articleType, new object[] { title, language });

        string resolvedTitle = (string)articleType.GetMethod("GetTitle").Invoke(article, null);
        string text = (string)articleType.GetMethod("GetArticleText").Invoke(article, null);
        IList images = (IList)articleType.GetMethod("GetImageArray").Invoke(article, null);

        Console.WriteLine("TITLE: " + resolvedTitle);
        Console.WriteLine("TEXT LENGTH: " + (text == null ? 0 : text.Length));
        Console.WriteLine("IMAGES: " + images.Count);

        if (images.Count > 0)
        {
            string imageName = (string)images[0];
            Type imageType = plugin.GetType("Wikipedia.WikipediaImage", true);
            object image = Activator.CreateInstance(imageType, new object[] { imageName, language });
            string file = (string)imageType.GetMethod("GetImageFilename").Invoke(image, null);
            Console.WriteLine("IMAGE NAME: " + imageName);
            Console.WriteLine("IMAGE FILE: " + file);
            if (!File.Exists(file))
            {
                Console.Error.WriteLine("Downloaded image does not exist.");
                return 3;
            }
            using (Image bitmap = Image.FromFile(file))
            {
                Console.WriteLine("IMAGE SIZE: " + bitmap.Width + "x" + bitmap.Height);
                if (bitmap.Width <= 0 || bitmap.Height <= 0)
                {
                    Console.Error.WriteLine("Downloaded image is not renderable.");
                    return 4;
                }
            }
        }

        if (string.IsNullOrEmpty(resolvedTitle) || text == null || text.Length == 0)
        {
            Console.Error.WriteLine("Article result is empty.");
            return 2;
        }
        return 0;
    }
}
