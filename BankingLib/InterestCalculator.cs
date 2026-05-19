using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingLib
{
    public class InterestCalculator
    {
        public decimal CalculateSimpleInterest(decimal principal, decimal rate, int years)
        {
            if (principal < 0) throw new ArgumentException("Principal cannot be negative.");
            if (rate < 0 || rate > 100) throw new ArgumentOutOfRangeException(nameof(rate));
            if (years <= 0) throw new ArgumentException("Years must be positive.");
            return principal * (rate / 100) * years;
        }

        public decimal CalculateCompoundInterest(decimal principal, decimal rate, int years)
        {
            if (principal < 0) throw new ArgumentException("Principal cannot be negative.");
            if (rate < 0 || rate > 100) throw new ArgumentOutOfRangeException(nameof(rate));
            if (years <= 0) throw new ArgumentException("Years must be positive.");
            return principal * ((decimal)Math.Pow((double)(1 + rate / 100), years)) - principal;
        }
    }

}
