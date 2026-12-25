An arrangement of the numbers 1 to `n` uses each of them exactly once, in some order. An inverse pair is two positions `i < j` where the number at `i` is larger than the number at `j`.

<figure data-figure="question"></figure>

Given `n` and `k`, return how many arrangements of 1 to `n` have exactly `k` inverse pairs. If there are none, return 0.

The count can be very large, so return it modulo 1,000,000,007.

## Constraints

- `1 <= n <= 1000`
- `0 <= k <= 1000`
