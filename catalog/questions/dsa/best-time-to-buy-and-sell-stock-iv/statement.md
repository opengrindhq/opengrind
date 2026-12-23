You are given the daily prices of one stock as a list, `prices`. Entry `i` is the price on day `i`. You are also given a limit, `k`.

You may make at most `k` trades. A trade is one buy followed by one sale on a later day. You can hold at most one share at a time, so you must sell before you buy again.

<figure data-figure="question"></figure>

Return the largest total profit you can make. If no trade makes money, return 0.

## Constraints

- `1 <= k <= 100`
- `1 <= prices.length <= 1000`
- `0 <= prices[i] <= 1000`
