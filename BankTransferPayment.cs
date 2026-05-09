using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignmect_2
{
    internal class BankTransferPayment : Payment
    {
        public string BankAccount { get; set; }

    }
}
