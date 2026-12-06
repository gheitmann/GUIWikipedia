#region Copyright (C) 2005-2011 Team MediaPortal

// Copyright (C) 2005-2011 Team MediaPortal
// http://www.team-mediaportal.com
// 
// MediaPortal is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation, either version 2 of the License, or
// (at your option) any later version.
// 
// MediaPortal is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
// GNU General Public License for more details.
// 
// You should have received a copy of the GNU General Public License
// along with MediaPortal. If not, see <http://www.gnu.org/licenses/>.

#endregion

using System;
using System.IO;
using System.Net;
using MediaPortal.Configuration;
using MediaPortal.GUI.Library;
using MediaPortal.Profile;

namespace Wikipedia
{
  /// <summary>
  /// This class holds all the logic to get an image from Wikipedia for further using in MP.
  /// </summary>
  public class WikipediaImage
  {
    #region vars

    private string WikipediaURL = "http://en.wikipedia.org/wiki/Special:Export/";
    private const string UserAgent = "Backdrop-MediaPortal/1.39 (MediaPortal skin; +https://github.com/gheitmann/Backdrop)";
    private string imagename = string.Empty;
    private string localfilename = string.Empty;
    private string imageurl = string.Empty;

    #endregion

    #region constructors

    /// <summary>This constructor creates a new WikipediaImage</summary>
    /// <summary>The name of the image and language need to be given</summary>
    /// <param name="imagename">The internal name of the image like "Bild_478.jpg" in "http://de.wikipedia.org/wiki/Bild:Bild_478.jpg"</param>
    /// <param name="language">Language of the Wikipedia page</param>
    public WikipediaImage(string imagename, string language)
    {
      SetLanguage(language);
      this.imagename = imagename;
      this.localfilename = MakeSafeFileName(imagename, GetSafeExtension(imagename));
      GetImageUrl();
      GetImageFile();
    }

    /// <summary>This constructor creates a new WikipediaArticle.</summary>
    /// <summary>Only called with a title string, language set to default.</summary>
    /// <param name="title">The article's title</param>
    public WikipediaImage(string imagename) : this(imagename, "Default") {}

    /// <summary>This constructor creates a new WikipediaArticle if no parameter is given.</summary>
    /// <summary>Uses an empty searchterm and the default language.</summary>
    public WikipediaImage() : this(string.Empty, "Default") {}

    #endregion

    #region class methods

    /// <summary>Gets the current MP language from mediaportal.xml and sets the Wikipedia URL accordingly</summary>
    private void SetLanguage(string language)
    {
      if (language == "Default")
      {
        Settings xmlreader = new MPSettings();
        language = xmlreader.GetValueAsString("gui", "language", "English");
      }

      Settings detailxmlreader = new Settings(Config.GetFile(Config.Dir.Config, "wikipedia.xml"));
      this.WikipediaURL = detailxmlreader.GetValueAsString(language, "imageurl", "http://en.wikipedia.org/wiki/Image:");
      Log.Info("Wikipedia: Image language set to " + language + ".");
    }

    /// <summary>Get the local filename of the downloaded image.</summary>
    /// <returns>String: filename of the downloaded image.</returns>
    public string GetImageFilename()
    {
      string name = this.localfilename;
      if (string.IsNullOrEmpty(name))
      {
        name = MakeSafeFileName(this.imagename, GetSafeExtension(this.imagename));
      }
      string imagelocal = Config.GetFile(Config.Dir.Thumbs, @"wikipedia\" + name);
      return imagelocal;
    }

    /// <summary>Returns a Windows-safe file name with an extension MediaPortal can display.</summary>
    private static string MakeSafeFileName(string name, string extension)
    {
      string working = (name ?? string.Empty).Replace('/', '_').Replace('\\', '_');

      // Sanitize before calling Path helpers: the .NET Framework Path methods
      // throw on characters such as < > : " | ? *.
      char[] invalid = Path.GetInvalidFileNameChars();
      char[] chars = working.ToCharArray();
      for (int i = 0; i < chars.Length; i++)
      {
        if (Array.IndexOf(invalid, chars[i]) >= 0)
        {
          chars[i] = '_';
        }
      }
      working = new string(chars);

      string stem = Path.GetFileNameWithoutExtension(working);
      if (string.IsNullOrEmpty(stem))
      {
        stem = "wikipedia_image";
      }

      stem = stem.Trim().TrimEnd('.');
      if (stem.Length > 120)
      {
        stem = stem.Substring(0, 120);
      }
      if (stem.Length == 0)
      {
        stem = "wikipedia_image";
      }

      extension = (extension ?? string.Empty).ToLowerInvariant();
      if (extension == ".jpeg")
      {
        extension = ".jpg";
      }
      if (extension != ".jpg" && extension != ".png" && extension != ".gif" && extension != ".bmp")
      {
        // MediaPortal cannot render SVG, TIFF or WebP textures; the API
        // thumbnail for those formats is always delivered as PNG.
        extension = ".png";
      }
      return stem + extension;
    }

    /// <summary>Getting the link to the image; prefers a rendered API thumbnail.</summary>
    /// <returns>String: parsed article</returns>
    private void GetImageUrl()
    {
      string host = new Uri(WikipediaURL).Host;
      string api = "https://" + host + "/w/api.php?action=query&titles=File:" +
                   Uri.EscapeDataString(this.imagename) +
                   "&prop=imageinfo&iiprop=url&iiurlwidth=1280&format=json&formatversion=2";
      Log.Info("Wikipedia: Trying to get image metadata: {0}", api);

      string json = string.Empty;
      try
      {
        WebClient client = new WebClient();
        client.Proxy.Credentials = CredentialCache.DefaultCredentials;
        client.Headers.Add("user-agent", UserAgent);
        client.Headers.Add("Accept", "application/json");
        json = client.DownloadString(api);
        Log.Info("Wikipedia: Success! Downloaded image metadata.");
      }
      catch (Exception e)
      {
        Log.Info("Wikipedia: Exception during downloading image metadata:");
        Log.Info(e.ToString());
      }

      // The API reports a rendered thumbnail (thumburl) for SVG and very large
      // originals; prefer it because MediaPortal cannot load SVG textures.
      string extracted = ExtractJsonUrl(json, "\"thumburl\":\"");
      if (extracted == string.Empty)
      {
        extracted = ExtractJsonUrl(json, "\"url\":\"");
      }

      if (extracted != string.Empty)
      {
        this.imageurl = extracted;
        string extension = GetSafeExtension(GetUrlWithoutQuery(this.imageurl));
        this.localfilename = MakeSafeFileName(this.imagename, extension);
        Log.Info("Wikipedia: URL of the image extracted from the API.");
        Log.Info(this.imageurl);
        Log.Info("Wikipedia: Local image file: " + this.localfilename);
      }
      else
      {
        // Older or third-party wikis: parse the file description page.
        GetImageUrlFromPage();
      }
    }

    private static string GetUrlWithoutQuery(string url)
    {
      int query = url.IndexOf('?');
      return query >= 0 ? url.Substring(0, query) : url;
    }

    /// <summary>Path.GetExtension wrapper that tolerates characters invalid in Windows paths.</summary>
    private static string GetSafeExtension(string name)
    {
      string working = (name ?? string.Empty).Replace('/', '_').Replace('\\', '_');
      char[] invalid = Path.GetInvalidFileNameChars();
      char[] chars = working.ToCharArray();
      for (int i = 0; i < chars.Length; i++)
      {
        if (Array.IndexOf(invalid, chars[i]) >= 0)
        {
          chars[i] = '_';
        }
      }
      return Path.GetExtension(new string(chars));
    }

    private static string ExtractJsonUrl(string json, string marker)
    {
      int start = json.IndexOf(marker, StringComparison.Ordinal);
      if (start < 0)
      {
        return string.Empty;
      }
      start += marker.Length;
      int end = json.IndexOf("\"", start);
      if (end <= start)
      {
        return string.Empty;
      }
      return json.Substring(start, end - start).Replace("\\/", "/").Replace("&amp;", "&");
    }

    private void GetImageUrlFromPage()
    {
      string imagepage = string.Empty;
      Uri url = new Uri(WikipediaURL + this.imagename);
      Log.Info("Wikipedia: Trying to get following Image page: {0}", url.ToString());

      try
      {
        WebClient client = new WebClient();
        client.Proxy.Credentials = CredentialCache.DefaultCredentials;
        client.Headers.Add("user-agent", UserAgent);
        Stream data = client.OpenRead(url);
        using (StreamReader reader = new StreamReader(data))
        {
          imagepage = reader.ReadToEnd();
          reader.Close();
        }

        Log.Info("Wikipedia: Success! Downloaded all data from the image page.");
      }
      catch (Exception e)
      {
        Log.Info("Wikipedia: Exception during downloading image page:");
        Log.Info(e.ToString());
      }

      if (imagepage.IndexOf("class=\"fullImageLink\"") >= 0)
      {
        int iStart = imagepage.IndexOf("class=\"fullImageLink\"");
        imagepage = imagepage.Substring(iStart, 1000);
        iStart = imagepage.IndexOf("href") + 6;
        int iEnd = imagepage.IndexOf("\"", iStart);
        this.imageurl = imagepage.Substring(iStart, iEnd - iStart);
        this.imageurl = this.imageurl.Replace("&amp;", "&").Replace("&quot;", "\"");
        if (this.imageurl.StartsWith("//"))
        {
          this.imageurl = "https:" + this.imageurl;
        }
        else if (this.imageurl.StartsWith("/"))
        {
          this.imageurl = new Uri(WikipediaURL).GetLeftPart(UriPartial.Authority) + this.imageurl;
        }
        Log.Info("Wikipedia: URL of full-size image extracted from the page.");
        this.localfilename = MakeSafeFileName(this.imagename, GetSafeExtension(GetUrlWithoutQuery(this.imageurl)));
        Log.Info("Wikipedia: Local image file: " + this.localfilename);
      }
      else
      {
        this.imageurl = string.Empty;
      }
    }

    /// <summary>Downloads the full-size image from the wikipedia page</summary>
    private void GetImageFile()
    {
      if (imageurl != "")
      {
        //Check if we already have the file.
        string thumbspath = Config.GetSubFolder(Config.Dir.Thumbs, @"wikipedia\");

        //Create the wikipedia subdir in thumbs when it not exists.
        if (!Directory.Exists(thumbspath))
        {
          Directory.CreateDirectory(thumbspath);
        }

        if (!File.Exists(thumbspath + localfilename) || new FileInfo(thumbspath + localfilename).Length == 0)
        {
          Log.Info("Wikipedia: Trying to get following URL: {0}", imageurl);
          // Here we get the image from the web and save it to disk
          try
          {
            WebClient client = new WebClient();
            client.Proxy.Credentials = CredentialCache.DefaultCredentials;
            client.Headers.Add("user-agent", "Backdrop-MediaPortal/1.39 (MediaPortal skin; +https://github.com/gheitmann/Backdrop)");
            string tempFile = thumbspath + localfilename + ".tmp";
            client.DownloadFile(imageurl, tempFile);
            if (new FileInfo(tempFile).Length == 0)
            {
              File.Delete(tempFile);
              throw new IOException("Downloaded image is empty.");
            }
            if (File.Exists(thumbspath + localfilename))
            {
              File.Delete(thumbspath + localfilename);
            }
            File.Move(tempFile, thumbspath + localfilename);
            Log.Info("Wikipedia: Success! Image downloaded to " + localfilename);
          }
          catch (Exception e)
          {
            Log.Info("Wikipedia: Exception during downloading:");
            Log.Info(e.ToString());
          }
        }
        else
        {
          Log.Info("Wikipedia: Image exists, no need to redownload!");
        }
      }
      else
      {
        Log.Info("Wikipedia: No imageurl. Can't download file.");
      }
    }

    #endregion
  }
}