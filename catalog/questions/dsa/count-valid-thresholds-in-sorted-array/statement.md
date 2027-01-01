You are given a list of `n` distinct integers, `complexities`, in any order. You are also given two integers `a` and `b`, with `a + b = n`.

An integer `X` is valid when both of these hold:

- exactly `a` values in the list are greater than or equal to `X`;
- exactly `b` values in the list are less than `X`.

<figure data-figure="question"></figure>

Return how many integers `X` are valid. `X` doesn't have to be in the list.

## Constraints

- `2 <= n <= 10^5`
- `a >= 1`, `b >= 1` and `a + b = n`
- `1 <= complexities[i] <= 10^9`
- All values in `complexities` are distinct.
