using System;
using System.IO;

namespace ImageSliderHtmlGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            // List of image URLs (modify these paths or URLs to your own images)
            string[] imageUrls = {
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/00.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/01.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/02.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/03.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/04.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/05.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/06.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/07.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/08.jpg",
                @"file:///C:/Users/Levente/Desktop/prog2_project/src/images/09.jpg"
            };
            string[] libraries = {
                @"/Cars",
                @"/America",
                @"/Cars/German",
                @"/Pictures",
                @"/Pictures/More_pics",
                @"/ThereIsNothingInHere",





            };

            string basePath = @"C:/Users/Levente/Desktop/prog2_project";

            // Generate the main HTML content with links
            string mainHtmlPath = Path.Combine(basePath, "index.html");
            string mainHtmlContent = GenerateMainHtmlContent(imageUrls,libraries,basePath);
            File.WriteAllText(mainHtmlPath, mainHtmlContent);
            Console.WriteLine($"Main HTML file created at {mainHtmlPath}");

            // Generate individual HTML files for each image
            for (int i = 0; i < imageUrls.Length; i++)
            {
                string individualHtmlPath = Path.Combine(basePath, $"0{i + 1}.html");
                string previousHtml = i > 0 ? $"0{i}.html" : null; // Previous image
                string nextHtml = i < imageUrls.Length - 1 ? $"0{i + 2}.html" : null; // Next image
                string individualHtmlContent = GenerateImageHtmlContent(imageUrls[i], previousHtml, nextHtml, i + 1, imageUrls.Length);
                File.WriteAllText(individualHtmlPath, individualHtmlContent);
                Console.WriteLine($"Individual HTML file for image {i + 1} created at {individualHtmlPath}");
            }
            for (int i = 0; i < libraries.Length; i++)
            {
                string individualHtmlPathForLibs = Path.Combine(basePath, libraries[i]);
                string previousHtml = i > 0 ? Path.Combine(basePath, libraries[i]):null; // Previous image
                string nextHtml = i < libraries.Length - 1 ? Path.Combine(basePath, libraries[i]) : null; // Next image
                string individualHtmlContent = GenerateImageHtmlContent(libraries[i], previousHtml, nextHtml, i + 1, libraries.Length);
                File.WriteAllText(individualHtmlPathForLibs, individualHtmlContent);
                Console.WriteLine($"Individual HTML file for library {i + 1} created at {individualHtmlPathForLibs}");
            }
        }
        


static string GenerateMainHtmlContent(string[] imageUrls, string[] libraries, string basePath)
        {
            // Generate a list of links for all images
            string links = "";
            for (int i = 0; i < imageUrls.Length; i++)
            {
                string linkPath = $"0{i + 1}.html";
                links += $"<li><a href='{linkPath}' target='_self'>Image {i + 1}</a></li>\n";
            }
            string PathLinks = "";
            for (int i = 0; i < libraries.Length; i++)
            {
                string linkPath2 = $"{basePath + libraries[i]}.html";

                PathLinks += $"<li><a href='{linkPath2}' target='_self'>'{libraries[i]}' </a></li>\n";
            }

            // Generate the main HTML structure
            string mainHtml = $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Images</title>
 <style>
                body {{
                    margin-top: 500px;
                }}
            </style>

        </head>

        <body>
        
            <h1>Library</h1>
            <ul>
                {PathLinks}
            </ul>
        
            <h1>Images</h1>
            <ul>
                {links}
            </ul>
            


        </body>
        </html>";

            return mainHtml;
        }

        static string GenerateImageHtmlContent(string imageUrl, string previousHtml, string nextHtml, int currentIndex, int totalImages)
        {
            // Generate navigation buttons (previous, next)
            string buttons = "";
            
                buttons += $"<button style='border: none; background: transparent;' onclick=\"location.href='{previousHtml}'\">&lt;&lt;</button>\n";
            
                buttons += $"<button style='border: none; background: transparent;' onclick=\"location.href='{nextHtml}'\">&gt;&gt;</button>\n";
            

            // Start page button (fixed position)
            string startButton = $@"
                <button id=""startPageButton"" style=""position: fixed; top: 20px; left: 20px; padding: 10px 20px; font-size: 18px; cursor: pointer; background: transparent; color:#333; border: none"" onclick=""location.href='index.html';"">
                    Start Page
                </button>";

            // HTML structure for the individual image page
            string individualHtml = $@"
        <!DOCTYPE html>
        <html lang='en'>
        <head>
            <meta charset='UTF-8'>
            <meta name='viewport' content='width=device-width, initial-scale=1.0'>
            <title>Image Display</title>
            <style>
                body {{
                    text-align: center;
                    
                }}
                button {{
                    background: transparent;
                    border: 2px solid #ccc;
                    color: #333;
                    font-size: 16px;
                    cursor: pointer;
                    padding: 10px 20px;
                    margin: 30px;
                }}
                button:hover {{
                    background-color: #ccc;
                    color: #fff;
                }}
                img {{
                    max-width: 80%;
                    height: auto;
                    border: 0px solid #ccc;
                    margin-bottom: 100px;
                }}
            </style>
        </head>
        <body>
            {startButton}
            <img id=""image"" src='{imageUrl}' alt=""Image {currentIndex}"" style=""max-width: 80%; height: auto; margin-top: 250px;"">
            <div>
                {buttons}
            </div>
            <script>
                document.addEventListener('DOMContentLoaded', () => {{
                    const currentIndex = {currentIndex}; // Current image index
                    const totalImages = {totalImages}; // Total number of images

                    // Get the image element
                    const image = document.getElementById('image');

                    // Add click event to navigate to the next page or start page
                    image.onclick = () => {{
                        if (currentIndex < totalImages) {{
                            location.href = `image${{currentIndex + 1}}.html`;
                        }} else {{
                            location.href = 'index.html';
                        }}
                    }};
                }});
            </script>
        </body>
        </html>";

            return individualHtml;
        }
    }
}
