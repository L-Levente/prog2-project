using System;
using System.IO;
using System.Linq;
using System.Runtime.ConstrainedExecution;

namespace ImageSliderHtmlGenerator
{
    class Program
    {
        static void Main(string[] args)
        {
            string baseDirectory = args[0];

            Console.WriteLine($"Generating index.html for directories under: {baseDirectory}");

            // Start processing directories recursively
            Console.WriteLine(baseDirectory);
            HtmlGenerator.ProcessDirectory(baseDirectory);

            Console.WriteLine("Index.html files have been generated for all folders.");
        }

      

        
        }
    }

