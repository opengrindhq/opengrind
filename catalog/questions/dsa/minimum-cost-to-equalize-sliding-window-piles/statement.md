You are given `heights`, a row of `n` piles, and a window size `k`. Pile `i` holds `heights[i]` dominoes.

For each window of `k` consecutive piles, find the least total cost to make every pile in that window the same height. Adding or removing one domino costs one unit. Each window is priced on its own, using the original heights. Levelling one window changes nothing for the next.

<figure data-figure="question"></figure>

Return the `n - k + 1` costs, from the leftmost window to the rightmost.

## Constraints

- `1 <= k <= n <= 10000`
- `1 <= heights[i] <= 10^5`
