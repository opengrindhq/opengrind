You track the latest price of several stocks. Each stock has a name made of lowercase letters. You get `Q` operations one at a time, in the order given, and must answer each one as it arrives.

An update sets the price of the stock with a given name. If that name is new, the stock joins the board. If the name was already there, its old price no longer counts; only the newest price does.

A query gives a number `K`. Sell at most `K` stocks at their current prices and collect as much money as you can. Since every price is zero or more, sell the `K` highest-priced stocks, or all of them if there are fewer than `K`. Return the total.

Implement the class `StockBoard` with two methods: `update(name, price)`, which returns nothing, and `query(k)`, which returns the total for that moment. Operations come in order. The tests check only the returned answers.

## Constraints

- `1 <= Q <= 10^5` (the number of operations, updates and queries together)
- Each name is 1 to 10 lowercase letters
- `0 <= price <= 10^9`
- `1 <= K <= 1000`
- The answer is at most 10^12, so it needs a 64-bit integer.
