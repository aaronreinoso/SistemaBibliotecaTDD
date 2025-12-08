// LibraryCore/Loan.cs
using System;

namespace LibraryCore
{
    public class Loan
    {
        public string BookCode { get; set; }
        public string UserCode { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; } // Null si no se ha devuelto

        public Loan(string bookCode, string userCode)
        {
            BookCode = bookCode;
            UserCode = userCode;
            LoanDate = DateTime.Now;
            ReturnDate = null;
        }
    }
}