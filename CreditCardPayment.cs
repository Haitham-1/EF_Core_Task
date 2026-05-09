using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core_Assignmect_2
{
    internal class CreditCardPayment : Payment
    {
        public string CardNumber { get; set; }

    }
}
