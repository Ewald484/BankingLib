using System;
using System.Collections.Generic;
using System.Text;
using BankingLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankingLib.MSTestTest
{
    [TestClass]
    public class BankAccountTest
    {
        private BankAccount _account;

        [ClassInitialize]
        public static void ClassSetup(TestContext context)
        {
            Console.WriteLine("Class setup before any tests run");
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            Console.WriteLine("Class cleanup after all tests run");
        }

        [TestInitialize]
        public void Setup()
        {
            _account = new BankAccount("Ewald", 1000);
        }

        [TestCleanup]
        public void Cleanup()
        {
            Console.WriteLine("Test has been completed");
        }

        [TestMethod]
        public void Transfer_ValidAmmount()
        {
            var targetAccount = new BankAccount("Target", 500);

            _account.Transfer(targetAccount, 300);

            Assert.AreEqual(700, _account.Balance);

            Assert.AreEqual(800, targetAccount.Balance);
        }


        [TestMethod]
        public void FullTransfer_LeaveZero()
        {
            var targetAccount = new BankAccount("Target", 0);
            _account.Transfer(targetAccount, 1000);
            Assert.AreEqual(0, _account.Balance);
        }

        [TestMethod]
        public void NewLogger_ReturnEmptyLog()
        {
            var logger = new TransactionLogger();

            var logs = logger.GetLogs();

            Assert.AreEqual(0, logs.Count());
        }

        [TestMethod]
        public void Withdraw_ExactBalance_LeaveZero()
        {
            _account.Withdraw(1000);
            Assert.AreEqual(0, _account.Balance);
        }

        [TestMethod]
        public void Accountholder_StoredCorrectly()
        {
            var account = new BankAccount("Ewald", 1000);
            Assert.AreEqual("Ewald", account.AccountHolder);
        }

        [TestMethod]
        public void Withdraw_WithNegativeAmount()
        {

            _account.Withdraw(-100);
            Assert.AreEqual(1100, _account.Balance);

        }

        [TestMethod]
        public void Withdraw_ValidAmount_DecreaseBalance()
        {
            _account.Withdraw(200);
            Assert.AreEqual(800, _account.Balance);
        }

        [TestMethod]
        public void Withdraw_HasCorrectInitialBalance()
        {

            var account = new BankAccount("Ewald", 1000);

            Assert.AreEqual(1000, account.Balance);

        }



        [TestMethod]
        public void Deposit_WithZeroAmount_ThrowsException()
        {
            try
            {
                // Act
                _account.Deposit(0);

                // If no exception happens, fail the test
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Test passes
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void Deposit_WithNegativeAmount_ThrowsException()
        {
            try
            {
                // Act
                _account.Deposit(-100);
                // If no exception happens, fail the test
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Test passes
                Assert.IsTrue(true);
            }

        }

        [TestMethod]
        public void Withdraw_WithAmountGreaterThanBalance_ThrowsException()
        {
            try
            {
                // Act
                _account.Withdraw(1500);
                // If no exception happens, fail the test
                Assert.Fail("Expected InvalidOperationException was not thrown.");
            }
            catch (InvalidOperationException)
            {
                // Test passes
                Assert.IsTrue(true);
            }



        }


        [TestMethod]
        public void Withdraw_WithNeagtiveAmount_ThrowsException()
        {
            try
            {
                // Act
                _account.Withdraw(-100);
                // If no exception happens, fail the test
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Test passes
                Assert.IsTrue(true);
            }
        }

        [TestMethod]
        public void Withdraw_WithZeroAmount_ThrowsException()
        {
            try
            {
                // Act
                _account.Withdraw(0);
                // If no exception happens, fail the test
                Assert.Fail("Expected ArgumentException was not thrown.");
            }
            catch (ArgumentException)
            {
                // Test passes
                Assert.IsTrue(true);
            }


        }
    }
}

