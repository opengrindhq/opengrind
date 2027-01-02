You are given a row of `N` heights, numbered from position 0, and two integers `K` and `H`. Any two heights next to each other differ by at most `K`. Heights may repeat.

<figure data-figure="question"></figure>

Return the smallest position `i` where `heights[i]` equals `H`. If `H` is nowhere in the row, return -1.

## Constraints

- `1 <= N <= 10^5`
- `1 <= K <= 10^9`
- `1 <= heights[i] <= 10^9`
- `1 <= H <= 10^9`
- `|heights[i] - heights[i + 1]| <= K` for every `i` from 0 to `N - 2`
