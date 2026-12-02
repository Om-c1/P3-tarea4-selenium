using NUnit.Framework;

namespace GestionProductosCRUD.Tests.Utils
{
    [SetUpFixture]
    public class TestSuiteSetup
    {
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            ReportManager.GetExtent();
        }

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            ReportManager.Flush();
        }
    }
}