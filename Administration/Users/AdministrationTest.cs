using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mobiread.Test;
using Mobiread.Test.AddUsers;
using Mobiread.Test.FiltersCheck;
using Mobiread.Test.Login;
using NUnit.Framework;
using Mobiread.Test.Utilities;

namespace Mobiread.Administration.Users
{
    [TestFixture]
    public class AdministrationTest : BasePage
    {
        [Test, Order(1)]
        public void PerformLogin_then_AddNewUsers()
        {
            TestLogger.Step("Administrator test started: Add new users flow.");

            // 1) Login
            TestLogger.Step("Opening login page and performing Administrator login.");
            LoginPage login = new LoginPage(driver);
            login.PerformLogin();

            TestLogger.Step("Login completed. Moving to Add User flow.");

            // 2) Add User
            AddUsersPage addUsers = new AddUsersPage(driver);
            addUsers.AddNewUsers();

            TestLogger.Step("Administrator add user flow completed successfully.");

        }
        [Test, Order(2)]
        public void Filters_Username_Name_Surname_CreatedOn_FromTo()
        {
            TestLogger.Step("Administrator filters test started.");

            var login = new LoginPage(driver);
            TestLogger.Step("Performing Administrator login for filters flow.");
            login.PerformLogin();

            // nëse duhet: driver.Url = "URL e Users page";

            var filters = new FiltersCheck(driver);

            TestLogger.Step("Applying Username filter.");
            filters.SetUsername("ketjona");
            TestLogger.Step("Applying Name filter.");
            filters.SetName("Ketjona");
            TestLogger.Step("Applying Surname filter.");
            filters.SetSurname("Mema");

            TestLogger.Step("Applying Created From filter.");
            filters.SetCreatedFrom(new System.DateTime(2025, 1, 1, 0, 0, 0));
            TestLogger.Step("Applying Created To filter.");
            filters.SetCreatedTo(new System.DateTime(2026, 12, 31, 23, 59, 59));

            TestLogger.Step("Submitting filters.");
            filters.ApplyFilters();
            // Shto assert sipas tabelës tënde

            TestLogger.Step("Clearing filters.");
            filters.ClearFilters();
            TestLogger.Step("Submitting cleared filters.");
            filters.ApplyFilters();

            TestLogger.Step("Administrator filters flow completed successfully.");
        }
    }
}
