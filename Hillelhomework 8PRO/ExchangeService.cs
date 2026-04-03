using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_8PRO
{
    public class ExchangeService
    {
        private static readonly Random _rng = new Random();

        public async Task<ExchangeResult> GetBinancePriceAsync(CancellationToken token)
        {
            int delay = _rng.Next(500, 4000);
            await Task.Delay(delay, token);
            return new ExchangeResult { Exchange = "Binance", Price = _rng.Next(60_000, 65_001), DelayMs = delay };
        }

        public async Task<ExchangeResult> GetCoinbasePriceAsync(CancellationToken token)
        {
            int delay = _rng.Next(500, 4000);
            await Task.Delay(delay, token);
            return new ExchangeResult { Exchange = "Coinbase", Price = _rng.Next(60_000, 65_001), DelayMs = delay };
        }

        public async Task<ExchangeResult> GetKrakenPriceAsync(CancellationToken token)
        {
            int delay = _rng.Next(500, 4000);
            await Task.Delay(delay, token);
            return new ExchangeResult { Exchange = "Kraken", Price = _rng.Next(60_000, 65_001), DelayMs = delay };
        }
    }
}
