using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using BankingLib;
using Moq;

namespace BankingLib.MSTestTest
{
    [TestClass]
    public class TransactionLoggerTests
    {

        [TestMethod]
        public void Log_AddsMessageSuccessfully()
        {

            var logger = new TransactionLogger();

            logger.Log("Deposit completed");

            Assert.AreEqual(1, logger.GetLogs().Count());

        }

        [TestMethod]
        public void Log_EmptyMessage_ThrowsArgumentException()
        {
            var logger = new TransactionLogger();
            try
            {
                logger.Log("");
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void MockLogger_VerifyLogCalled()
        {
            var mocklogger = new Mock<ITransactionLogger>();

            mocklogger.Object.Log("Deposit Made");

            mocklogger.Verify(m => m.Log("Deposit Made"), Times.Once);


        }
    }
}
