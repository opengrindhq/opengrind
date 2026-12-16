You are given `prices`, the price of one stock over a number of consecutive days: `prices[i]` is its price on day `i`.

You may make at most one trade: buy one share on some day, then sell that share on a strictly later day. The profit of the trade is the selling price minus the buying price.

<figure data-figure="question"></figure>

Return the largest profit you can make. If no trade makes a positive profit, return `0`: you simply don't trade.

## Constraints

- `1 <= prices.length <= 10^5`
- `0 <= prices[i] <= 10^4`
