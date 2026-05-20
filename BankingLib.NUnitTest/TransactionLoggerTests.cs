using System;
using System.Collections.Generic;
using System.Text;
using BankingLib;


namespace BankingLib.NUnitTest
{
    [TestFixture]
    public class  TransactionLoggerTests
    {

        [Test]
        public void Log_AddsMessageToLogs()
        {
            var logger = new TransactionLogger();

            logger.Log("Successful Deposit");

            Assert.That(logger.GetLogs().Count(), Is.EqualTo(1));
        }

        [Test]
        public void GetLogs_NewLogger_ReturnsEmptyLogs()
        {
            var logger = new TransactionLogger();
           
            Assert.That(logger.GetLogs().Count(), Is.EqualTo(0));
        }

        [Test]
        public void Log_EmptyMessage_ThrowsException()
        {
            var logger = new TransactionLogger();
            Assert.Throws<ArgumentException>(() => logger.Log(""));
        }
    }
}
