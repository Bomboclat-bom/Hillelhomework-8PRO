using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_8PRO
{
    public class ExchangeResult
    {
        public string Exchange { get; set; }
        public decimal Price { get; set; }
        public int DelayMs { get; set; }

        public override string ToString() =>
            $"{Exchange,-12} | ${Price:N0} | responded in {DelayMs}ms";
    }
}
