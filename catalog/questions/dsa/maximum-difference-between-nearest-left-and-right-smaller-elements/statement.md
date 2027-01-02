You are given an integer array `arr`.

For each position `i`, find two values:

- the nearest value to the left of `i` that is strictly smaller than `arr[i]`;
- the nearest value to the right of `i` that is strictly smaller than `arr[i]`.

If a side has no such value, use 0 for that side.

<figure data-figure="question"></figure>

The difference at a position is the absolute difference between its two values. Return the largest difference over all positions.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^4 <= arr[i] <= 10^4`
