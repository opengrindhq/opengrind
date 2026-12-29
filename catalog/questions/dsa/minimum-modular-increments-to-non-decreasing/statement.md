You are given an integer `modulus` and a list of integers `values`. Every value is at least 0 and less than `modulus`.

In one operation, you pick any of the positions: none, some or all of them. Each picked value goes up by 1. A value of `modulus - 1` can't go higher, so it becomes 0 instead.

<figure data-figure="question"></figure>

Return the fewest operations that make the list non-decreasing, which means no value is smaller than the one before it. If the list is already in that order, the answer is 0.

## Constraints

- `1 <= values.length <= 10^5`
- `1 <= modulus <= 10^5`
- `0 <= values[i] < modulus`
