using static System.Net.Mime.MediaTypeNames;
using System.Drawing;
using System.Reflection;

public static class HtmlGenerator
{
    public static void ProcessDirectory(string directory)
    {
        
        string[] images = Directory.GetFiles(directory, "*.*")
            .Where(file => file.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                           file.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                           file.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        string[] subdirectories = Directory.GetDirectories(directory);

        CreateIndexHtml(directory, images, subdirectories);

        foreach (string subdirectory in subdirectories)
        {
            ProcessDirectory(subdirectory);
        }
    }

    public static void CreateIndexHtml(string directory, string[] images, string[] subdirectories)
    {
        string indexPath = Path.Combine(directory, "index.html");

        string[] imageHtmlPaths = images.Select(image => Path.GetFileNameWithoutExtension(image) + ".html").ToArray();
        string[] relativeSubdirectoryPaths = subdirectories.Select(subdir => Path.GetFileName(subdir)).ToArray();
        Console.WriteLine(directory);

        string htmlContent = GenerateMainHtmlContent(imageHtmlPaths, relativeSubdirectoryPaths, images,directory);

        File.WriteAllText(indexPath, htmlContent);

        for (int i = 0; i < images.Length; i++)
        {
            string imageHtmlPath = Path.Combine(directory, Path.GetFileNameWithoutExtension(images[i]) + ".html");
            string previousHtml = i > 0 ? Path.GetFileNameWithoutExtension(images[i - 1]) + ".html" : null;
            string nextHtml = i < images.Length - 1 ? Path.GetFileNameWithoutExtension(images[i + 1]) + ".html" : null;

            string imageHtmlContent = GenerateImageHtmlContent(
                Path.GetFileName(images[i]),
                previousHtml,
                nextHtml
            );

            File.WriteAllText(imageHtmlPath, imageHtmlContent);
        }
    }

    public static string GenerateMainHtmlContent(string[] imageHtmlPaths, string[] directoryUrls, string[] images,string directory)
    {
        string imageLinks = string.Join("\n", images.Select(image =>
        {
            string fileName = Path.GetFileName(image);
            string htmlFileName = Path.GetFileNameWithoutExtension(image) + ".html";
            return $"<li><a href='{htmlFileName}'>{fileName}</a></li>";
        }));

        string directoryLinks = string.Join("\n", directoryUrls.Select(directoryUrl =>
        {
            return $"<li><a href='{directoryUrl}/index.html'>{directoryUrl}</a></li>";
        }));
       

        string startButton = $@"
            <button id=""startPageButton"" style=""position: fixed ;  top: 10px; left: 1px; padding: 10px 20px; font-size: 18px; cursor: pointer; background: transparent; color:#333; border: none"" onclick=""location.href='/C:/Users/Levente/Desktop/src/images/index.html';"">
                Start Page
            </button>";

        string backButton = $@"
    <button id=""back"" style=""position: fixed; top: 75px; left: 1px; padding: 10px 10px; font-size: 18px; cursor: pointer; background: transparent; color:#333; border: none"" 
        onclick=""let currentPath = window.location.pathname;
                 if (currentPath.endsWith('/images/index.html')) {{
                     location.reload(); 
                 }} else {{
                     let parentPath = currentPath.substring(0, currentPath.lastIndexOf('/', currentPath.lastIndexOf('/') - 1) + 1) + 'index.html';
                     location.href = parentPath; 
                 }}"">
        ^^
    </button>";



        return $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Index</title>
            <style>
                body {{margin-top: 50px; font-family: Arial, sans-serif;}}
                ul {{list-style-type: none;}}
                li {{margin: 5px 0;}}
<style>
        body {{

            text-align: left;
            font-family: Arial, sans-serif;
        }}
        button {{
            background: transparent;
            border: 2px solid #ccc;
            color: #333;
            font-size: 16px;
            cursor: pointer;
            padding: 10px 10px;
            margin: 10px;
            margin-top: 10px;
        }}
        button:hover {{
            background-color: #ccc;
            color: #fff;
        }}
            </style>

        </head>
        <body>
            {startButton}
            {backButton}
            <h1>Directories</h1>
            <ul>{directoryLinks}</ul>
            <h1>Images</h1>
            <ul>{imageLinks}</ul>
        </body>
        </html>";
    }

    public static string GenerateImageHtmlContent(string imageUrl, string previousHtml, string nextHtml)
    {
        string previousButton = $"<button style='border: none; background: transparent;' onclick=\"location.href='{previousHtml}'\">&lt;&lt;</button>\n";

        string nextButton = $"<button style='border: none; background: transparent;' onclick=\"location.href = '{nextHtml}'\">&gt;&gt;</button>\n";
        string startButton = $@"
            <button id=""startPageButton"" style=""position: fixed ;  top: 10px; left: 1px; padding: 10px 20px; font-size: 18px; cursor: pointer; background: transparent; color:#333; border: none"" onclick=""location.href='/C:/Users/Levente/Desktop/src/images/index.html';"">
                Start Page
            </button>";
        string backButton = $@"
            <button id=""back"" style=""position: fixed; top: 75px; left: 1px; padding: 10px 10px; font-size: 18px; cursor: pointer; background: transparent; color:#333; border: none"" onclick=""location.href=' src/../index.html';"">
                ^^
            </button>";


        return $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Image</title>
<style>
        body {{

            text-align: left;
            font-family: Arial, sans-serif;
        }}
        button {{
            background: transparent;
            border: 2px solid #ccc;
            color: #333;
            font-size: 16px;
            cursor: pointer;
            padding: 10px 10px;
            margin: 10px;
            margin-top: 10px;
        }}
        button:hover {{
            background-color: #ccc;
            color: #fff;
        }}
        img {{
            max-width: 80 px;
            height: 250px;
            width: 250px;
            margin-top: 150px;
        }}
    </style>

        </head>
        <body>
            {startButton}
            {backButton}
<a href='{nextHtml}'>
            <img src='{imageUrl}' alt='Image'>
</a>            
<div>
                {previousButton} {nextButton}
            </div>
        </body>
        </html>";
    }
}