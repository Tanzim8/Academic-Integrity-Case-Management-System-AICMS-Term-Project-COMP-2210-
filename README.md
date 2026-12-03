# Academic-Integrity-Case-Management-System-AICMS-Term-Project-COMP-2210-
ACIMS is the term project I have built with my partner for COMP 2210 course in Thompson Rivers University. 


This application is mainly designed to manage academic integrity case records based on Academic INtegrity Case Report form. This app allows user to create, search, see, update, delete case records using a command line interface.

Techologies used - 
1. Python - App logic and user interaction
2. C# Windows Forms - GUI
3. SQLite3 - Database for storing case records
4. JSON - Communication between Python and C# GUI
5. Git and GitHub - Version control and project management

Features: 
1. Create Case
2. Search Case (Searcing cases based on unique record id)
3. Display Cases
4. Update Cases (Updating specific fields of a case)
5. Delete Cases (Deleting cases based on unique record id)
6. Input validation (Ensures user inputs the right values in the right fields)


Features: 

Faculty
1. Create Case
2. Search Cases by ID, student name, student number or faculty name
3. View, update and delete assigned cases
4. Add faculty comments and follow-up information.

Student
1. View assigned cases
2. Review case details
3. Submit student acknowledgment and response
4. Add and update student comments

Admin
1. View all cases
2. Search cases by ID, student name, student number or faculty name, view case details
3. Delete cases
4. View all registered users and their roles

General Features:
1. User registration and login
2. Role-based access control (Faculty, Student, Admin)
3. Input validation and error handling
4. Password hashing(bcrypt)
5. Persistent database storage (SQLite)

System Architecture:

1. Front-end: C# Windows Forms GUI
2. Back-end: Python, connected to frontend through bridge.py
3. Database: SQLite3 for storing case records and user information



Database: 
1. Users
2. ed_case_info
3. ed_case_comments
4. ed_case_acknowledgment
5. ed_case_review

Project Structure: 

![Project Structure](AcademicIntegrityCaseManagement/assets/project_structure.png)

How to run: 
1. Install Python 3.14 and Visual Studio with .NET desktop development workload.
2. Clone the repository to your local machine or extract the submitted ZIP file..
3. Open a terminal inside the AcademicIntegrityCaseManagement directory.
4. Install the required Python dependency using python -m pip install bcrypt.
4.1. Python must be added to PATH during installation and that .NET 8 is required.
5. Create the data directory and initialize the database.
5.1. Install Python 3.14 (enable Add Python to PATH) and Visual Studio with .NET desktop development workload.
5.2. 5. Create the data directory and initialize the database using the following commands:

   New-Item -ItemType Directory -Force data

   python -c "from services.records import initialize_database; initialize_database()"

6. Run python create_admin.py to create an administrator account.
7. Open AICMS_GUI/AICMS_GUI.sln in Visual Studio.
8. Press F5 to launch the application.


Course Info: 
Course: COMP 2210 - Programming Methods
Institution: Thompson River University
Project: Academic Integrity Case Management System

Contributers: Group 13
1. M Tanzim Rahman 
   ID - T00716893
   Tru Email - t00716893@mytru.ca
2. Sapnil Shuva
   ID - T00726132
   Tru Email - t00726132@mytru.ca

