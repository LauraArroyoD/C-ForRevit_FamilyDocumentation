using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Forms;

using Application = Autodesk.Revit.ApplicationServices.Application;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
using Transform = Autodesk.Revit.DB.Transform;

namespace FamilyDocumentationForRevit.DOC
{
    [Transaction(TransactionMode.Manual)]
    internal class txt: IExternalCommand
    {

        public Result Execute (ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;

            //Create TXT form instance 

            TXT_Form txt_form = new TXT_Form(doc); 
            txt_form.ShowDialog();



            return Result.Succeeded;
        }
    }
}
