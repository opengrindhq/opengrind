One stock is on sale for several days, and its price changes from day to day. You have a fixed budget.

Days are counted from 1. The list `prices` holds the price on each day, so `prices[i - 1]` is the price of one stock on day `i`. On day `i` you may buy at most `i` stocks, each at that day's price. What you buy on one day doesn't change the limit of another.

The picture below shows the first example.

<figure data-figure="question"></figure>

Given `prices` and the budget `amount`, return the most stocks you can buy without spending more than `amount`. You don't have to buy on every day, or spend all the money. If you can't afford any stock, return 0.

## Constraints

- `1 <= prices.length <= 3000`
- `1 <= prices[i] <= 10^9`
- `1 <= amount <= 10^9`
