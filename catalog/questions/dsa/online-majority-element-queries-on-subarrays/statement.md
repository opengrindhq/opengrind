Build a structure from an array `arr` of integers. It must answer many range questions quickly.

- Creating the structure takes `arr`.
- `query(left, right, threshold)` looks at the positions from `left` to `right`, both included. It returns the value that appears at least `threshold` times among them, or -1 if no value does.

In any query, at most one value can reach the threshold, because the threshold is more than half of the window.

## Constraints

- The array has between 1 and 2 * 10^4 entries, and each entry is between 1 and 2 * 10^4.
- `0 <= left <= right`, and `right` is less than the length of `arr`.
- `threshold` is at most the number of positions in the window, and more than half of them.
- At most 10^4 calls are made to `query`.
