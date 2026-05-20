using System;
using System.Collections.Generic;
using System.Text;
using BankingLib;

namespace BankingLib.NUnitTest
{
    [TestFixture]
    public class BankAccountTests
    {
        private BankAccount _account;

        [SetUp]
        public void Setup()
        {
            _account = new BankAccount("Ewald", 1000);
        }

        [TearDown]
        public void Cleanup()
        {
            Console.WriteLine("Test has been completed");
        }

        [Test]
        public void Deposit_IncreaseBalance()
        {

            decimal depositAmount = 500;

            _account.Deposit(depositAmount);

            Assert.That(_account.Balance, Is.EqualTo(1500));

        }

        [Test]

        public void Withdraw_DecreaseBalance()
        {
            decimal withdrawAmount = 300;

            _account.Withdraw(withdrawAmount);

            Assert.That(_account.Balance, Is.EqualTo(700));
        }

        [Test]

        public void NewAccount_HasInitialBalance()
        {
            var account = new BankAccount("Ewald", 1000);

            Assert.That(account.Balance, Is.EqualTo(1000));
        }

        [Test]
        public void Multiple_Deposits_UpdateBalance()
        {
            _account.Deposit(200);
            _account.Deposit(300);
            Assert.That(_account.Balance, Is.EqualTo(1500));
        }

        public void Withdrwal_ExactBalance_SetsBalanceToZero()
        {
            _account.Withdraw(1000);
            Assert.That(_account.Balance, Is.EqualTo(0));
        }

        [Test]
        public void Transfer_ValidTransfer_UpdatesBothAccounts()
        {
            var targetAccount = new BankAccount("Target", 500);
            _account.Transfer(targetAccount, 200);

            Assert.That(_account.Balance, Is.EqualTo(800));

            Assert.That(targetAccount.Balance, Is.EqualTo(700));
        }

        // Exception handling tests


        [Test]
        [Category("ExceptionHandling")]
        public void Deposit_ZeroAmount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => _account.Deposit(0));
        }

        [Test]
        [Category("ExceptionHandling")]
        public void Deposit_NegativeAmount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => _account.Deposit(-100));
        }

        [Test]
        [Category("ExceptionHandling")]
        public void Withdraw_NegativeAmount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => _account.Withdraw(-100));
        }

        [Test]
        [Category("ExceptionHandling")]
        public void Withdraw_ZeroAmount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => _account.Withdraw(0));
        }


        [Test]
        [Category("ExceptionHandling")]
        public void Withdraw_ExceedBalance_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() => _account.Withdraw(1500));
        }

        [Test]
        [Category("ExceptionHandling")]
        public void CreateAccount_EmptyOwnerName_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => new BankAccount("", 1000));
        }

      
        [Test]
        [Category("ExceptionHandling")]
        public void CreateAccount_NegativeInitialBalance_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() => new BankAccount("Ewald", -500));
        }
    }
}
