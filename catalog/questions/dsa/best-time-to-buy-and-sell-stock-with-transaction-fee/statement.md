You are given a list `prices`, where `prices[i]` is the price of one share on day `i`, and an integer `fee`. Days are numbered from 0.

You may make as many trades as you like. A trade is one buy and one later sale. You can hold at most one share, so sell it before you buy again.

Each sale costs the fee once. Buying costs nothing extra. A trade's profit is the selling price, minus the buying price, minus the fee.

<figure data-figure="question"></figure>

Return the largest total profit you can make. If no trade makes money, return `0`.

## Constraints

- `1 <= prices.length <= 5 * 10^4`
- `1 <= prices[i] < 5 * 10^4`
- `0 <= fee < 5 * 10^4`
- Prices and the fee are whole numbers, and prices can repeat.
