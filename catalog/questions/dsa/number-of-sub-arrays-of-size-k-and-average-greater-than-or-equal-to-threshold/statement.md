Take a list `arr` of whole numbers, plus two numbers `k` and `threshold`. Count the runs of exactly `k` neighbouring entries of `arr` whose average is at least `threshold`.

A run is a sub-array: `k` entries in a row, with no gaps. Its average is its sum divided by `k`.

Return how many runs qualify.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^4`
- `1 <= k <= arr.length`
- `0 <= threshold <= 10^4`
