You get an integer array `arr` of length `n` and an integer `k`. Treat `arr` as a circle, so the element after the last one is the first one.

A window is `k` neighbouring elements on this circle. A window may wrap from the end of the array back to the start.

In one operation you add 1 to, or subtract 1 from, any single element. Return the fewest operations that make the sum of every window of length `k` equal.

## Constraints

- `1 <= k <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
