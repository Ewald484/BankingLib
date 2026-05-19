using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingLib
{
    public interface ITransactionLogger
    {
        void Log(string message);
        IEnumerable<string> GetLogs();
    }

    public class TransactionLogger : ITransactionLogger
    {
        private readonly List<string> _logs = new List<string>();

        public void Log(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Log message cannot be empty.");
            _logs.Add($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
        }

        public IEnumerable<string> GetLogs() => _logs.AsReadOnly();
    }

}
