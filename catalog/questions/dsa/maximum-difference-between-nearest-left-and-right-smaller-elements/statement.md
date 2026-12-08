You are given an integer array `arr` of length `n`.

For every position `i`, find two values:

- the value of the nearest element to the left of `i` that is strictly smaller than `arr[i]`;
- the value of the nearest element to the right of `i` that is strictly smaller than `arr[i]`.

If no such element exists on that side, the value for that side is 0.

For each position, take the absolute difference between its left value and its right value. Return the largest of these differences over all positions.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^4 <= arr[i] <= 10^4`
