using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_8PRO
{
    public class PriceFetcher
    {
        private readonly ExchangeService _service = new ExchangeService();

        public async Task FetchAllPrices()
        {
            Console.WriteLine("MODE: Fetch All (Task.WhenAll) ");
            Console.WriteLine("Searching... Press 'S' to cancel.");

            using CancellationTokenSource cts = new CancellationTokenSource();

            Task keyListener = Task.Run(() =>
            {
                while (!cts.Token.IsCancellationRequested)
                {
                    if (Console.KeyAvailable && Console.ReadKey(intercept: true).Key == ConsoleKey.S)
                    {
                        cts.Cancel();
                        break;
                    }
                    Thread.Sleep(100);
                }
            });

            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                ExchangeResult[] results = await Task.WhenAll(
                    _service.GetBinancePriceAsync(cts.Token),
                    _service.GetCoinbasePriceAsync(cts.Token),
                    _service.GetKrakenPriceAsync(cts.Token)
                );

                sw.Stop();

                Console.WriteLine("Results:");
                foreach (ExchangeResult r in results)
                    Console.WriteLine($"  {r}");

                decimal avg = results.Average(r => r.Price);
                Console.WriteLine($"Average price : ${avg:N0}");
                Console.WriteLine($"Total time    : {sw.ElapsedMilliseconds}ms");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Operation canceled by user.");
            }
            finally
            {
                if (!cts.IsCancellationRequested)
                    cts.Cancel();

                await keyListener;
            }
        }

        public async Task FetchFastestPrice()
        {
            Console.WriteLine(" MODE: Fast Deal (Task.WhenAny)");

            using CancellationTokenSource cts = new CancellationTokenSource();

            Task<ExchangeResult> binance = _service.GetBinancePriceAsync(cts.Token);
            Task<ExchangeResult> coinbase = _service.GetCoinbasePriceAsync(cts.Token);
            Task<ExchangeResult> kraken = _service.GetKrakenPriceAsync(cts.Token);

            Task<ExchangeResult> winner = (Task<ExchangeResult>)await Task.WhenAny(binance, coinbase, kraken);
            ExchangeResult result = await winner;

            cts.Cancel();

            Console.WriteLine($"First response: {result}");
            Console.WriteLine($"Winner: {result.Exchange} with ${result.Price:N0}");
        }

        public async Task FetchWithTimeout()
        {
            Console.WriteLine(" MODE: With Timeout (2.5 sec) ");

            using CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(2500);

            try
            {
                ExchangeResult[] results = await Task.WhenAll(
                    _service.GetBinancePriceAsync(cts.Token),
                    _service.GetCoinbasePriceAsync(cts.Token),
                    _service.GetKrakenPriceAsync(cts.Token)
                );

                Console.WriteLine("Results received in time:");
                foreach (ExchangeResult r in results)
                    Console.WriteLine($"  {r}");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Network timeout: The exchanges are not responding.");
            }
        }
    }
}
