A hidden array has at least two values. All of them are equal except one, which is larger than the rest. Return the index of the larger value, counting from 0.

You can't see the values. You're given `reader`, which offers two methods:

- `length()` returns how many values the array holds.
- `compareSub(l, r, x, y)` compares two sums: the values from index `l` to `r`, and the values from index `x` to `y`. Both ends are included. It returns `1` if the first sum is larger, `-1` if the second is larger, and `0` if they are equal.

The two ranges must be the same length, with `l <= r` and `x <= y`. Any other call fails.

<figure data-figure="question"></figure>

You may call `compareSub` at most 20 times. More than that fails. Calls to `length` don't count.

## Constraints

- `2 <= length <= 5 * 10^5`
- `1 <= value <= 100` for every value in the array
