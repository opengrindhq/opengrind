You get an integer array `arr` of length `n` and an integer `k`. Treat `arr` as a circle: after the last element comes the first one.

A window is `k` neighbouring elements on this circle. A window can start at any position, so it may wrap from the end of the array back to the start.

<figure data-figure="question"></figure>

One operation adds 1 to any one element or subtracts 1 from it. Return the fewest operations that make the sums of all windows equal. If they are equal already, return 0.

## Constraints

- `1 <= k <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
