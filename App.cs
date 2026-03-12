#region Namespaces
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Media.Imaging;

#endregion

namespace FamilyDocumentationForRevit
{
    internal class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication a)
        {
            // Create a ribbon tab (if it doesn't exist already)
            string tabName = "DOC";

            try
            {
                a.CreateRibbonTab(tabName);
            }
            catch
            {
            }

            // Create a new ribbon panel
            RibbonPanel panel = a.CreateRibbonPanel(tabName, "My Panel");

            // Create PushButtonData and add PushButtonData to the panel. 
            PushButtonData button1 = new PushButtonData("Command1", "Type Views", Assembly.GetExecutingAssembly().Location, "FamilyDocumentationForRevit.DOC.WF_call")
            {
                LongDescription = "Create floorplans, internal elevations, external elevations and/or an isometric view of one or several family types.",
                //Assign an image to the button by using the function defined below
                LargeImage = LoadEmbeddedImage("FamilyDocumentationForRevit.views.png")
            };

            RibbonItem ribbonItem = panel.AddItem(button1);

            // Create PushButtonData and add PushButtonData to the panel. 
            PushButtonData button2 = new PushButtonData("Command2", "Transmittal", Assembly.GetExecutingAssembly().Location, "FamilyDocumentationForRevit.DOC.txt")
            {
                LongDescription = "Create a transmittal containing all sheet numbers, names, and revisions on sheets.",
                //Assign an image to the button by using the function defined below
                LargeImage = LoadEmbeddedImage("FamilyDocumentationForRevit.transmittal.png")
            };

            RibbonItem ribbonItem2 = panel.AddItem(button2);

            return Result.Succeeded;
        }


        //Define function to allow embedded resources to be used as images for the buttons 
        private BitmapImage LoadEmbeddedImage(string resourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {

                //return null and avoid exception if stream is not found 
                if (stream == null)
                {
                    return null;
                }


                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = stream;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                return image;
            }
        }
        

        public Result OnShutdown(UIControlledApplication a)
        {
            return Result.Succeeded;
        }
    }
}
