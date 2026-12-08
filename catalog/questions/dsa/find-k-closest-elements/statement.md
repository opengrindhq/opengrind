You are given a sorted list of integers `arr`, and two integers `k` and `x`. Pick `k` entries of the list that lie nearest to `x`, and return them in ascending order.

Value `a` counts as nearer to `x` than value `b` when `a` is a smaller distance from `x`. If both are the same distance from `x`, the smaller value counts as nearer. Each entry of the list is its own pick, so a repeated value can be picked more than once.

## Constraints

- `1 <= k <= arr.length`
- `1 <= arr.length <= 10^4`
- `arr` is sorted in ascending order. Repeated values are allowed.
- `-10^4 <= arr[i] <= 10^4` and `-10^4 <= x <= 10^4`
