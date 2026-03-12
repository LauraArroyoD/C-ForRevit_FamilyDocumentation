using Autodesk.Revit.Creation;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB; 
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Forms;
using System.IO; 
using Document = Autodesk.Revit.DB.Document;
using Path = System.IO.Path;


namespace FamilyDocumentationForRevit.DOC
{

    public partial class TXT_Form : Window
    {
        //declare variables we are going to use. We will use a document, and the selected folder string
        private Document _doc; 
        private string selectedFolder = "";

        //declare constructor. We will need a document and initialization. 
        public TXT_Form(Document doc)
        {
            _doc = doc;
            InitializeComponent(); 
        }


        #region export button 
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //make sure the user has chosen a folder. 
            if (selectedFolder == null || selectedFolder ==string.Empty)
            {
                Autodesk.Revit.UI.TaskDialog.Show("Warning", "Please choose a folder"); 

            }

            else
            {
                //Once we have a folder, create document adding txt document name to the path and creating a streamwriter 
                string completePath = Path.Combine(selectedFolder, "Transmittal.txt"); 
                using (StreamWriter writer = new StreamWriter(completePath))
                {
                    //Write header 
                    writer.WriteLine("Sheet Number \t | \tSheet Name \t | \tRevisions\t | \t"); 
                    writer.WriteLine("----------------------------------------");

                    //collect all sheets and order them by sheet number 
                    FilteredElementCollector sheetCol = new FilteredElementCollector(_doc).OfClass(typeof(ViewSheet)); 
                    List<ViewSheet> shList = sheetCol.Cast<ViewSheet>().OrderBy(x => x.SheetNumber).ToList();

                    /*
                     * Get data for each sheet. We want to collect the following data: 
                     * sheet number
                     * sheet name
                     * revisions 
                     */
                    foreach (ViewSheet sheet in shList)
                    {
                        string shNumber = sheet.SheetNumber; 
                        string shName= sheet.Name;
                        string shRevs = "";

                        List<string> revs = new List<string>();
                        foreach (ElementId revId in sheet.GetAllRevisionIds())
                        {
                            revs.Add(_doc.GetElement(revId).Name); 
                        }
                        if (revs.Count !=0)
                        { 
                            shRevs = string.Join(" , ", revs); 
                        }

                        writer.WriteLine(shNumber + " | " + shName + " | " + shRevs); 



                    }
                    //Inform user task has been successfully completed 
                    Autodesk.Revit.UI.TaskDialog.Show("Success", "The transmittal has been created successfully"); 
                }
            }
            this.Hide();
        }

        #endregion

        #region cancel button 
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
        #endregion

        #region browse button 
        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            //open browser 
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog()== System.Windows.Forms.DialogResult.OK)
                {
                    //store path in variable 
                    selectedFolder = folderDialog.SelectedPath;
                    //add path as text to the textbox. 
                    tBox.Text = selectedFolder;
                }
            }
        }
        #endregion

        private void tBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
