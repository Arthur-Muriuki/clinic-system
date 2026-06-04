## Electronic Patient Management System (EPMS) — Prototype
A lightweight, event-driven desktop application built using VB.Net and the .NET Framework inside Visual Studio. This project was developed as a functional prototype for CPP 2202 Assignment One to address the operational inefficiencies, data fragmentation, and security risks associated with manual, paper-based registration systems in outpatient healthcare clinics.

## Features
Digital Patient Registration: A clean Graphical User Interface (GUI) that allows clinic receptionists to input critical patient demographics (Patient ID, Full Name, and Phone Number) with built-in validation to prevent empty submissions.

Instant Record Retrieval: A dynamic, real-time search module. By leveraging the TextChanged event handler, the system automatically filters the entire data grid letter-by-letter as the user types a name.

In-Memory Data Persistence: Utilizes an internal DataTable structure seamlessly bound to a DataGridView UI component to instantly stage, display, and manage active records without system lag.

## Application Preview
When the application is compiled and executed, data entries are saved and filtered instantly. Below is a snapshot of the operational interface showing active data persistence and the user interface layout:

Note: The file Screenshot 2026-06-04 183339.png illustrates the live search bar and data grid components functioning together in the finalized prototype.

## Technologies Used
Language: Visual Basic .NET (VB.Net)

Framework: .NET Framework (Windows Forms Application)

IDE: Visual Studio 2022 / 2019

Data Architecture: ADO.NET DataTable & Data-Binding Engine

## How To Run the Project Locally
To open, inspect, and run this application on your machine, follow these steps:

Prerequisites: Ensure you have Visual Studio installed with the .NET desktop development workload enabled.

## Clone the Repository:

git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git

3.  **Open the Project:**
    *   Navigate into the project root directory.
    *   Double-click the solution file (`.sln`) to launch it directly in Visual Studio.
4.  **Compile and Run:**
    *   Press the green **Start** button (or press `F5`) on the top toolbar.
    *   Input test data into the fields, click **Save Record**, and test the real-time interaction by typing into the **Search** box.

---

## Code Structure

The core architecture relies on event-driven principles handling UI states natively:
*   `Form1_Load`: Dynamically builds the underlying data schema.
*   `btnSave_Click`: Intercepts inputs, triggers formatting validations, updates the data layer, and flushes form states.
*   `txtSearch_TextChanged`: Executes inline SQL-like `RowFilter` text queries dynamically
