You are given a positive integer `n`. Consider the integers from 1 through `n`.

A pivot is an integer `x` in that range where the total of 1 through `x` equals the total of `x` through `n`. Both totals include `x`.

Return the pivot, or `-1` if there is none. No `n` has more than one pivot.

The picture below shows the two totals for `n = 7`, with one `x` to try.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
