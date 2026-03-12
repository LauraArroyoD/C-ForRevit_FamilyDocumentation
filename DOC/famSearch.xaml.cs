using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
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
using FamilyDocumentationForRevit.DOC.Views;
using TextBox=System.Windows.Controls.TextBox; 
using Transform = Autodesk.Revit.DB.Transform; 

namespace FamilyDocumentationForRevit.DOC
{

    public partial class famSearch : Window
    {
        //define variable document which we will need for the constructor 
        private Document doc;

        //Define Constructor method
        public famSearch(Document document )
        {
            InitializeComponent();
            doc = document;
            //When we initialize the document, we will also need to load the families in the combo box so the user can pick one. 
            LoadFamiliesCBox(); 
        }
        
        //define method that allows the combo box to only show family names 
        private void LoadFamiliesCBox()
        {
            //Create colector and turn it into a list of family symbols from where you can extract the name of the family as string 
            FilteredElementCollector famCol = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol));
            List<FamilySymbol> fams = famCol.Cast<FamilySymbol>().ToList();
            
            //make a list of strings saving only the family name and only once (distinct) and alphabetically (order)
            List<string> famNames = fams.Select(f => f.Family.Name).Distinct().Order().ToList();

            //make the list above the source of the combo box
            CBoxFamilies.ItemsSource = famNames; 

        }

        //define the method that allows the list box to only show types names belonging to the selected family 
        private void LoadTypesLBox()
        {
            FilteredElementCollector famCol = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol));

            List<FamilySymbol> fams = famCol.Cast<FamilySymbol>().Where(f => f.Family.Name == CBoxFamilies.SelectedItem.ToString()).ToList();
            
            //Store list as strings that we can use as a source as input for the list box
            List<string> typeNames = fams.Select(f => f.Name).Distinct().Order().ToList();
            LBoxTypes.ItemsSource = typeNames;
            
        }

        
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //We are going to use the function that loads the types so we can visualize them in the listbox. 
            LoadTypesLBox(); 
        }


        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


        private void ISO_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void EE_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void IE_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void FP_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void CP_Checked(object sender, RoutedEventArgs e)
        {

        }

        //___________________________ DEFINE BUTTON FUNCTIONS _________________________________
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (CBoxFamilies.SelectedItem != null)
            {            
                //store the name of the family chosen by the user
                string selectedFamName = CBoxFamilies.SelectedItem.ToString();

                //Search for family symbols whose family name matches the selected family name 
                FamilySymbol famSym = new FilteredElementCollector(doc).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault(f => f.Family.Name == selectedFamName);
            }
            if (LBoxTypes.SelectedItem != null)
            {
                //store selected types from family as string list
                List<string> selectedTypesSt = LBoxTypes.SelectedItems.Cast<string>().ToList();

                //We are about to make a change to the model. We need to create a transaction. 
                using (Transaction tx = new Transaction(doc))
                {
                    tx.SetName("Create Views");
                    tx.Start();

                    //We are about to create the selected views for as many types as the user has selected. 
                    foreach (string f in selectedTypesSt)

                    {
                        //We first need to find an instance to document that matches the criteria given by the user. 
                        FilteredElementCollector instancescol = new FilteredElementCollector(doc).OfClass(typeof(FamilyInstance));
                        FamilyInstance instance = instancescol.Cast<FamilyInstance>().FirstOrDefault(t => t.Name == f);

                        //make sure instances exist 
                        if (instance != null)
                        {
                            #region Parameter search

                            //Obtain family parameters as per our standards 

                            double elem_wid = 0;
                            double elem_dep = 0;
                            double elem_h = 0;

                            //these are the standard parameters our company uses for families. Our protocol. 
                            Parameter widthParam = instance.LookupParameter("Width_MPI");
                            Parameter depthParam = instance.LookupParameter("Depth_MPI");
                            Parameter heightParam = instance.LookupParameter("Height_MPI");

                            FamilySymbol fam = instance.Symbol;

                            //Define an offset. 
                            double offsetmm = 30;
                            double offsetinternal = UnitUtils.ConvertToInternalUnits(offsetmm, UnitTypeId.Millimeters);

                            //sometimes the parameter is used as instance and sometimes as type parameter. Make sure we cover both cases. 
                            //so, if the parameter doesn't exist as instance parameter, let's try to see if it exists as a symbol parameter. 
                            if (widthParam != null)
                            {
                                elem_wid = widthParam.AsDouble();

                            }
                            else
                            {
                                widthParam = fam.LookupParameter("Width_MPI");
                                elem_wid = widthParam.AsDouble();

                            }



                            if (depthParam != null)
                            {
                                elem_dep = depthParam.AsDouble();

                            }
                            else
                            {
                                depthParam = fam.LookupParameter("Depth_MPI");
                                elem_dep = depthParam.AsDouble();

                            }




                            if (heightParam != null)
                            {
                                elem_h = heightParam.AsDouble();

                            }
                            else
                            {
                                heightParam = fam.LookupParameter("Height_MPI");
                                elem_h = heightParam.AsDouble();

                            }

                            #endregion
                            
                            //Obtain family instance box, max, min and med. 
                            BoundingBoxXYZ bBox = instance.get_BoundingBox(null);

                            XYZ bBoxMin = bBox.Min;
                            XYZ bBoxMax = bBox.Max;
                            XYZ bBoxMed = (bBoxMin + bBoxMax) / 2;

                            //obtain transform element from
                            Transform instanceTrans = instance.GetTransform();
                            instanceTrans.Origin = bBoxMed;


                            //_______________________________________________________________________________

                            //We are mostly going to use sections to document the object. 
                            ElementId viewFamilyTypeId = doc.GetDefaultElementTypeId(ElementTypeGroup.ViewTypeSection);


                            if (IE.IsChecked == true)
                            {
                                #region IE1
                                //get X, Y and Z space vectors for the instance 
                                XYZ basis_x1 = instanceTrans.BasisX.Normalize();
                                XYZ basis_y1 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z1 = instanceTrans.BasisY.Normalize();

                                //create a transform and use orientation from the instance above 
                                Transform finalTrans1 = Transform.Identity;
                                finalTrans1.Origin = instanceTrans.Origin;
                                finalTrans1.BasisX = basis_x1;
                                finalTrans1.BasisY = basis_y1;
                                finalTrans1.BasisZ = basis_z1;

                                //create bounding box and apply previous transform. 
                                BoundingBoxXYZ finalBBox1 = new BoundingBoxXYZ();
                                finalBBox1.Transform = finalTrans1;

                                //set max and min. The origin is the center point of the family instance.
                                //Since we want to create the external elevations and our "Z" parameter is the Y parameter, our min point needs to be in the center, the origin. The 0 point.  
                                finalBBox1.Min = new XYZ(-elem_wid / 2 - offsetinternal, -elem_h / 2 - offsetinternal, 0 );
                                finalBBox1.Max = new XYZ(elem_wid / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_dep / 2 + offsetinternal);

                                //Create section using previous bounding box and assign name. 
                                ViewSection SectionIE1 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox1);
                                SectionIE1.Name = "C#_INTERNAL ELEVATION 1_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                                
                                #region IE2

                                //repeat process above but rotate the box so that we document a different elevation 
                                XYZ basis_x2 = -instanceTrans.BasisX.Normalize();
                                XYZ basis_y2 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z2 = -instanceTrans.BasisY.Normalize();

                                Transform finalTrans2 = Transform.Identity;
                                finalTrans2.Origin = instanceTrans.Origin;
                                finalTrans2.BasisX = basis_x2;
                                finalTrans2.BasisY = basis_y2;
                                finalTrans2.BasisZ = basis_z2;


                                BoundingBoxXYZ finalBBox2 = new BoundingBoxXYZ();
                                finalBBox2.Transform = finalTrans2;

                                finalBBox2.Min = new XYZ(-elem_wid / 2 - offsetinternal, -elem_h / 2 - offsetinternal, 0);
                                finalBBox2.Max = new XYZ(elem_wid / 2 + offsetinternal, elem_h / 2 +  offsetinternal, elem_dep / 2 + offsetinternal);

                                ViewSection SectionIE2 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox2);
                                SectionIE2.Name = "C#_INTERNAL ELEVATION 2_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                                #region IE3
                                //repeat process above but rotate the box so that we document a different elevation 

                                XYZ basis_x3 = -instanceTrans.BasisY.Normalize();
                                XYZ basis_y3 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z3 = -instanceTrans.BasisX.Normalize();

                                Transform finalTrans3 = Transform.Identity;
                                finalTrans3.Origin = instanceTrans.Origin;
                                finalTrans3.BasisX = basis_x3;
                                finalTrans3.BasisY = basis_y3;
                                finalTrans3.BasisZ = basis_z3;


                                BoundingBoxXYZ finalBBox3 = new BoundingBoxXYZ();
                                finalBBox3.Transform = finalTrans3;

                                finalBBox3.Min = new XYZ(-elem_dep / 2 - offsetinternal, -elem_h / 2 - offsetinternal, 0);
                                finalBBox3.Max = new XYZ(elem_dep / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_wid / 2 + offsetinternal);

                                ViewSection SectionIE3 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox3);
                                SectionIE3.Name = "C#_INTERNAL ELEVATION 3_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                                #region IE4
                                //repeat process above but rotate the box so that we document a different elevation 

                                XYZ basis_x4 = instanceTrans.BasisY.Normalize();
                                XYZ basis_y4 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z4 = instanceTrans.BasisX.Normalize();

                                Transform finalTrans4 = Transform.Identity;
                                finalTrans4.Origin = instanceTrans.Origin;
                                finalTrans4.BasisX = basis_x4;
                                finalTrans4.BasisY = basis_y4;
                                finalTrans4.BasisZ = basis_z4;


                                BoundingBoxXYZ finalBBox4 = new BoundingBoxXYZ();
                                finalBBox4.Transform = finalTrans4;

                                finalBBox4.Min = new XYZ(-elem_dep / 2 - offsetinternal, -elem_h / 2 - offsetinternal, 0);
                                finalBBox4.Max = new XYZ(elem_dep / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_wid / 2 + offsetinternal);

                                ViewSection SectionIE4 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox4);
                                SectionIE4.Name = "C#_INTERNAL ELEVATION 4_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                            }
                            if (EE.IsChecked == true)
                            {
                                #region EE1
                                //repeat same process as internal elevations. 
                                XYZ basis_x1 = instanceTrans.BasisX.Normalize();
                                XYZ basis_y1 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z1 = instanceTrans.BasisY.Normalize();

                                Transform finalTrans1 = Transform.Identity;
                                finalTrans1.Origin = instanceTrans.Origin;
                                finalTrans1.BasisX = basis_x1;
                                finalTrans1.BasisY = basis_y1;
                                finalTrans1.BasisZ = basis_z1;


                                BoundingBoxXYZ finalBBox1 = new BoundingBoxXYZ();
                                finalBBox1.Transform = finalTrans1;

                                //this time, we want to create external elevations. For that reason, we no longer want the min to start in 0. We want it to start in one of the extremes and give it a little bit of offset. 
                                finalBBox1.Min = new XYZ(-elem_wid / 2 - offsetinternal, -elem_h / 2 - offsetinternal, -elem_dep / 2 - offsetinternal);
                                finalBBox1.Max = new XYZ(elem_wid / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_dep / 2 + offsetinternal);

                                ViewSection SectionEE1 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox1);
                                SectionEE1.Name = "C#_EXTERNAL ELEVATION 1_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion


                                #region EE2
                                //repeat process above but rotate the box so that we document a different elevation 
                                XYZ basis_x2 = -instanceTrans.BasisX.Normalize();
                                XYZ basis_y2 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z2 = -instanceTrans.BasisY.Normalize();

                                Transform finalTrans2 = Transform.Identity;
                                finalTrans2.Origin = instanceTrans.Origin;
                                finalTrans2.BasisX = basis_x2;
                                finalTrans2.BasisY = basis_y2;
                                finalTrans2.BasisZ = basis_z2;


                                BoundingBoxXYZ finalBBox2 = new BoundingBoxXYZ();
                                finalBBox2.Transform = finalTrans2;

                                finalBBox2.Min = new XYZ(-elem_wid / 2 - offsetinternal, -elem_h / 2 - offsetinternal, -elem_dep / 2 - offsetinternal);
                                finalBBox2.Max = new XYZ(elem_wid / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_dep / 2 + offsetinternal);

                                ViewSection SectionEE2 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox2);
                                SectionEE2.Name = "C#_EXTERNAL ELEVATION 2_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                                #region EE3
                                //repeat process above but rotate the box so that we document a different elevation 
                                XYZ basis_x3 = -instanceTrans.BasisY.Normalize();
                                XYZ basis_y3 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z3 = -instanceTrans.BasisX.Normalize();

                                Transform finalTrans3 = Transform.Identity;
                                finalTrans3.Origin = instanceTrans.Origin;
                                finalTrans3.BasisX = basis_x3;
                                finalTrans3.BasisY = basis_y3;
                                finalTrans3.BasisZ = basis_z3;


                                BoundingBoxXYZ finalBBox3 = new BoundingBoxXYZ();
                                finalBBox3.Transform = finalTrans3;

                                finalBBox3.Min = new XYZ(-elem_dep / 2 - offsetinternal, -elem_h / 2 - offsetinternal, -elem_wid / 2 - offsetinternal);
                                finalBBox3.Max = new XYZ(elem_dep / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_wid / 2 + offsetinternal);

                                ViewSection SectionEE3 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox3);
                                SectionEE3.Name = "C#_EXTERNAL ELEVATION 3_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                                #region EE4
                                //repeat process above but rotate the box so that we document a different elevation 
                                XYZ basis_x4 = instanceTrans.BasisY.Normalize();
                                XYZ basis_y4 = instanceTrans.BasisZ.Normalize();
                                XYZ basis_z4 = instanceTrans.BasisX.Normalize();

                                Transform finalTrans4 = Transform.Identity;
                                finalTrans4.Origin = instanceTrans.Origin;
                                finalTrans4.BasisX = basis_x4;
                                finalTrans4.BasisY = basis_y4;
                                finalTrans4.BasisZ = basis_z4;


                                BoundingBoxXYZ finalBBox4 = new BoundingBoxXYZ();
                                finalBBox4.Transform = finalTrans4;

                                finalBBox4.Min = new XYZ(-elem_dep / 2 - offsetinternal, -elem_h / 2 - offsetinternal, -elem_wid / 2 - offsetinternal);
                                finalBBox4.Max = new XYZ(elem_dep / 2 + offsetinternal, elem_h / 2 + offsetinternal, elem_wid / 2 + offsetinternal);

                                ViewSection SectionEE4 = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox4);
                                SectionEE4.Name = "C#_EXTERNAL ELEVATION 4_" + instance.Symbol.Family.Name + instance.Name;
                                #endregion

                            }
                            if (FP.IsChecked == true)
                            {
                                //repeat process above but rotate the box so that we document floorplan.
                                //Instead of our main plane being XZ like before, it's going to be XY now.  

                                XYZ basis_x = instanceTrans.BasisX.Normalize();
                                XYZ basis_y = -instanceTrans.BasisY.Normalize();
                                XYZ basis_z = -instanceTrans.BasisZ.Normalize();

                                Transform finalTrans = Transform.Identity;
                                finalTrans.Origin = instanceTrans.Origin;
                                finalTrans.BasisX = basis_x;
                                finalTrans.BasisY = basis_y;
                                finalTrans.BasisZ = basis_z;


                                BoundingBoxXYZ finalBBox = new BoundingBoxXYZ();
                                finalBBox.Transform = finalTrans;

                                finalBBox.Min = new XYZ(-elem_wid / 2-offsetinternal , -elem_dep / 2 - offsetinternal, 0);
                                finalBBox.Max = new XYZ(elem_wid / 2+offsetinternal, elem_dep / 2 + offsetinternal, elem_h/2+5*offsetinternal);

                                ViewSection SectionFP = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox);                               
                                SectionFP.Name = "C#_FLOORPLAN_" + instance.Symbol.Family.Name + instance.Name ;

                            }
                            if (CP.IsChecked == true)
                            {
                                //repeat process above but rotate the box so that we document floorplan.
                                //Instead of our main plane being XZ like before, it's going to be XY now.  
                                XYZ basis_x = instanceTrans.BasisX.Normalize();
                                XYZ basis_y = instanceTrans.BasisY.Normalize();
                                XYZ basis_z = instanceTrans.BasisZ.Normalize();

                                Transform finalTrans = Transform.Identity;
                                finalTrans.Origin = instanceTrans.Origin;
                                finalTrans.BasisX = basis_x;
                                finalTrans.BasisY = basis_y;
                                finalTrans.BasisZ = basis_z;


                                BoundingBoxXYZ finalBBox = new BoundingBoxXYZ();
                                finalBBox.Transform = finalTrans;

                                finalBBox.Min = new XYZ(-elem_wid / 2 - offsetinternal, -elem_dep / 2 - offsetinternal, 0);
                                finalBBox.Max = new XYZ(elem_wid / 2 + offsetinternal, elem_dep / 2 + offsetinternal, elem_h / 2 + 5 * offsetinternal);

                                ViewSection SectionCP = ViewSection.CreateSection(doc, viewFamilyTypeId, finalBBox);
                                SectionCP.Name = "C#_CEILING PLAN_" + instance.Symbol.Family.Name + instance.Name;

                            }
                            if (ISO.IsChecked == true)
                            {
                                //repeat process above. No need to rotate here. 
                                XYZ basis_x = instanceTrans.BasisX.Normalize();
                                XYZ basis_y = instanceTrans.BasisY.Normalize();
                                XYZ basis_z = instanceTrans.BasisZ.Normalize();

                                Transform finalTrans = Transform.Identity;
                                finalTrans.Origin = instanceTrans.Origin;
                                finalTrans.BasisX = basis_x;
                                finalTrans.BasisY = basis_y;
                                finalTrans.BasisZ = basis_z;

                                BoundingBoxXYZ finalBBox = new BoundingBoxXYZ();
                                finalBBox.Transform = finalTrans;

                                finalBBox.Min = new XYZ(-elem_wid / 2 , -elem_dep / 2 , -elem_h / 2);
                                finalBBox.Max = new XYZ(elem_wid / 2 , elem_dep / 2 , elem_h / 2);

                                ElementId viewFamilyIsoId = doc.GetDefaultElementTypeId(ElementTypeGroup.ViewType3D);

                                View3D IsoView = View3D.CreateIsometric(doc, viewFamilyIsoId);
                                IsoView.SetSectionBox(finalBBox);
                                IsoView.Name = "C#_ISOMETRIC_" + instance.Symbol.Family.Name + instance.Name;

                            }
                        }

                    }
                    tx.Commit();


                }
                
            }
            this.Hide(); 

        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }
    }
}
