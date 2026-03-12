using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Documents;
using System.Windows.Media;
using Application = Autodesk.Revit.ApplicationServices.Application;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;

namespace FamilyDocumentationForRevit.DOC.Views
{
    [Transaction(TransactionMode.Manual)]
    internal class Floorplans : IExternalCommand
    {
        public static bBoxData bBoxClass { get; set;}

        //Create constructor method 

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Application app = uiapp.Application;
            Document doc = uidoc.Document;

            XYZ bBoxMin = bBoxClass.bBox.Min;
            XYZ bBoxMax = bBoxClass.bBox.Max;

            //offset in mmm 
            double offset = 20;
            double offsetInternal = UnitUtils.ConvertToInternalUnits(offset, UnitTypeId.Millimeters);

            double elem_length = (bBoxMax.X + offset) - (bBoxMin.X - offset); 
            double elem_width = (bBoxMax.Y + offset) - (bBoxMin.Y - offset);
            double elem_height = (bBoxMax.Z + offset) - (bBoxMin.Z - offset);

            TaskDialog.Show("Test", "Estas en la clase FLOORPLANS");




            return Result.Succeeded; 
        }
    }
}
