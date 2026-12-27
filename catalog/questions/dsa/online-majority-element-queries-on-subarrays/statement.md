Build a structure from an array `arr` of positive integers. It must answer many questions about ranges of the array quickly.

- Creating the structure takes `arr`. The array never changes after that.
- `query(left, right, threshold)` looks at the positions from `left` to `right`, both included. Positions start at 0. It returns the value that appears at least `threshold` times among them, or -1 if no value does.

The threshold is always more than half the number of positions in the range. So at most one value can reach it.

<figure data-figure="question"></figure>

## Constraints

- The array has between 1 and 2 * 10^4 values, and each value is between 1 and 2 * 10^4. Values can repeat.
- `0 <= left <= right`, and `right` is less than the length of `arr`.
- `threshold` is at most the number of positions in the range, and more than half of it.
- At most 10^4 calls are made to `query`.
