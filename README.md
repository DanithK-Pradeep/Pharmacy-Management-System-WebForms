Pharmacy Management System
A web-based solution designed to streamline pharmacy operations, manage medicine stocks, and facilitate order processing between different organizational roles.

🚀 Features
Role-Based Access Control: Dedicated interfaces for Admin, Stockkeeper, and Pharmacy staff.

Inventory Management: Comprehensive medicine and category tracking.

Order Workflow: Integrated system for placing and managing drug orders.

Performance Monitoring: Configured with Microsoft Application Insights for real-time telemetry.

🛠️ Tech Stack
Backend: C# / ASP.NET WebForms (.NET Framework 4.5.2)

Frontend: WebForms (ASPX), Bootstrap 5, jQuery

Tooling: Microsoft.CodeDom.Providers.DotNetCompilerPlatform, Application Insights

📂 Project Structure
/views/Admin: Management modules for sellers, stockkeepers, suppliers, and medicines.

/views/Stockkeeper: Inventory and stock maintenance portal.

/views/PharmacyOrder: Retail order processing and login.

/Assets: CSS, JavaScript (Bootstrap), and UI image assets.

🔐 Default Credentials
For initial setup and testing, use the following credentials to access the administrative dashboard:

Username : Admin

Password : 1234

⚙️ Installation & Setup
Clone the repository to your local machine.

Open Pharmacynew.csproj in Visual Studio 2015 or later.

Restore the NuGet packages (includes Application Insights and Compiler Platforms).

Ensure IIS Express is configured to run on http://localhost:54345/.

Set website/website.html  as the start page.

Build and Run the project ($F5$).
