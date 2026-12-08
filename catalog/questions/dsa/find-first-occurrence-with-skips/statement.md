You are given a row of `N` heights, numbered from position 0, and two integers `K` and `H`. Neighbouring heights differ by at most `K`: for every position `i` from 0 to `N - 2`, the absolute difference between `heights[i]` and `heights[i + 1]` is at most `K`.

Return the smallest position `i` where `heights[i]` equals `H`. If `H` does not appear anywhere in the row, return -1.

## Constraints

- `1 <= N <= 10^5`
- `1 <= K <= 10^9`
- `1 <= heights[i] <= 10^9`
- `1 <= H <= 10^9`
- Adjacent heights differ by at most `K`.
