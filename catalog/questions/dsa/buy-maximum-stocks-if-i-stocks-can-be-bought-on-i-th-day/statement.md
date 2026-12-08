Each day has a stock price, and you have a fixed budget. Every stock costs the price of the day you buy it on.

The list `prices` gives the price of one stock on each day, counting days from 1, so `prices[i - 1]` is the price on day `i`. On day `i` you may buy at most `i` stocks at that price. Each day's limit is separate: it doesn't depend on what you bought on other days. There is an unlimited supply of stock.

Given the list `prices` and the budget `amount`, return the most stocks you can buy without spending more than `amount`. You may buy nothing.

## Constraints

- `1 <= prices.length <= 3000`
- `1 <= prices[i] <= 10^9`
- `1 <= amount <= 10^9`
