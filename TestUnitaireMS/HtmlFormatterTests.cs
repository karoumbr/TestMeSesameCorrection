using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestMeConsole.Fondamentaux;

namespace TestUnitaireMS
{
    [TestClass]
    public class HtmlFormatterTests
    {

        public HtmlFormatter htmlFormatter;

        [TestInitialize]
        public void setUp()
        {
            htmlFormatter = new HtmlFormatter();
        }
        [TestMethod()]
        public void FormatAsBold_bonjour()
        {
            Assert.AreEqual("<strong>Bonjour</strong>", htmlFormatter.FormatAsBold("Bonjour"));
        }
        [TestMethod()]
        public void FormatAsBold_bonjour2()
        {
            Assert.AreEqual("<strong>bonjour</strong>", htmlFormatter.FormatAsBold("Bonjour"));
        }


    }
}
