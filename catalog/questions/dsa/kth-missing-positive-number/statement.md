You are given `arr`, a list of positive integers in strictly increasing order, and a positive integer `k`.

A positive integer is missing if it is not in `arr`. Return the `k`-th smallest missing one.

The answer may be smaller than the first number in `arr`, or larger than the last.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 1000`
- `1 <= arr[i] <= 1000`
- `1 <= k <= 1000`
- `arr[i] < arr[i + 1]` for every valid `i`
