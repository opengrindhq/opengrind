A hidden array has at least two values. Every value is the same except one, which is larger than all the others. You cannot see the values. Instead, the `reader` object gives you two methods:

- `length()` returns the number of values, `n`.
- `compareSub(l, r, x, y)` compares the sum of the values from index `l` to index `r`, both included, with the sum of the values from index `x` to index `y`, both included. It returns 1 if the first sum is larger, 0 if the two sums are equal, and -1 if the first sum is smaller. Both ranges are non-empty, with `l <= r` and `x <= y`.

Return the index of the larger value.

`compareSub` may be called at most 20 times.

## Constraints

- `2 <= arr.length <= 5 * 10^5`
- `1 <= arr[i] <= 100`
- All values are equal except one, which is larger than all the others.
- `compareSub` is called at most 20 times.
