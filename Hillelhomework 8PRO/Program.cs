using Hillelhomework_8PRO;

PriceFetcher fetcher = new PriceFetcher();

await fetcher.FetchAllPrices();
await fetcher.FetchFastestPrice();
await fetcher.FetchWithTimeout();