using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Tests
{
    [TestClass()]
    public class EcTests
    {
        [TestMethod()]
        public void FormatTest()
        {
            string result = Ec.Format(4.123);
            Assert.AreEqual("4.12", result);
        }
    }
}