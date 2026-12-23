You are given a list `prices`, where `prices[i]` is the price of a stock on day `i`. Days are numbered from 0.

On any day you may buy a share, sell the share you hold, or do both. You can hold at most one share at a time, and you can trade as many times as you like.

<figure data-figure="question"></figure>

Return the largest total profit you can make. A share you never sell earns nothing, but you have still paid for it. If no trade makes money, return `0`.

## Constraints

- `1 <= prices.length <= 3 * 10^4`
- `0 <= prices[i] <= 10^4`
- Every price is a whole number, and prices can repeat.
