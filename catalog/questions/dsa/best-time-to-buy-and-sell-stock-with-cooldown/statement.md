You are given the daily prices of one stock as a list. Entry `i` is the price on day `i`.

You may make as many trades as you like, but you can hold at most one share at a time, so you must sell before you buy again. A sale comes with a cooldown: you cannot buy on the day right after you sell.

Return the largest profit you can make. If no profit is possible, return 0.

## Constraints

- `1 <= prices.length <= 5000`
- `0 <= prices[i] <= 1000`
