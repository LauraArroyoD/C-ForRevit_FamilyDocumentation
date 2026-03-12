# FamilyDocumentationForRevit

A high-efficiency Revit Add-in developed in **C#** and **.NET 8.0** for Autodesk Revit 2025. This tool automates the generation of technical documentation and manages transmittal data through a custom Ribbon Panel.

## ⚠️ Critical Requirement: Parameter Naming Standards
For the **Type Views** command to function correctly, your Revit families **must** contain the following parameters exactly as named (Case Sensitive). The script uses these to define the BoundingBox size for section generation:

* `Width_MPI`
* `Height_MPI`
* `Depth_MPI`

> **Note:** If these parameters are missing or named differently, the view generation logic will not be able to calculate the boundaries.

## Main Features

The add-in creates a dedicated Ribbon Panel containing two primary commands:

### 1. Type Views (Automated Documentation)
This tool automates the creation of 2D and 3D views for specific family types.
* **Smart Filtering:** Users can select a family from a dropdown (populated via `LoadFamiliesCBox`) and then choose multiple types from a ListBox.
* **Automated View Creation:** Generates Floor Plans, Ceiling Plans, Internal/External Elevations, and Isometric views automatically.
* **Geometric Precision:** * Calculates instance dimensions (Width, Height, Depth) based on company standards.
    * Configures a custom **Bounding Box** oriented via coordinate transformation (Transform) to match the family's directional vectors.
    * Uses section views precisely placed and oriented to document each selected type.

### 2. Transmittal (Sheet Revision Export)
A management tool to track project documentation status.
* **Path Selection:** Integrated "Browse" button using `FolderBrowserDialog` to define the output directory.
* **Data Extraction:** Collects all project sheets (ViewSheet), sorting them by sheet number.
* **Report Generation:** Exports a `.txt` file containing the sheet number, name, and all assigned revisions, formatted with " | " separators for easy reading.

## Installation & Usage
1. Compile the solution in **x64** for Revit 2025.
2. Copy `FamilyDocumentationForRevit.addin` and the `.dll` to:
   `%AppData%\Autodesk\Revit\Addins\2025`
3. Launch Revit and find the "FamilyDocumentation" tab.

---
*Developed as part of the Revit Programming Module.*