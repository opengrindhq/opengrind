A board shows the current price of each stock. You get operations one at a time and answer each query as it arrives.

Implement the class `StockBoard`:

- `StockBoard()` starts with no stocks.
- `update(name, price)` sets the price of the stock called `name`. A new name joins the board. For a name already there, the new price replaces the old one.
- `query(k)` returns the most money you can collect by selling at most `k` stocks at their current prices.

Each stock can be sold once per query. If there are fewer than `k` stocks, sell them all. An empty board gives 0. A query only asks: every stock stays on the board, at the same price.

The picture below lists the calls of the first example, in order. Under each call is what it is given.

<figure data-figure="question"></figure>

## Constraints

- There are between 1 and 10^5 calls to `update` and `query` together.
- Each name is 1 to 10 lowercase letters.
- `0 <= price <= 10^9`
- `1 <= k <= 1000`
- Different stocks can have the same price.
- The answer is at most 10^12, so it needs a 64-bit integer.
