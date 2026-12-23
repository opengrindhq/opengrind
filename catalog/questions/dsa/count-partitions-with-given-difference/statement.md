You are given a list `arr` of non-negative integers and a non-negative integer `diff`. Split the positions of `arr` into two groups, S1 and S2, so that every position is in exactly one of them. A group may be empty, and its sum is then 0.

<figure data-figure="question"></figure>

Count the choices of S1 for which the sum of S1 minus the sum of S2 equals `diff`. Equal values at different positions give different choices. If no choice works, the count is 0.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= len(arr) <= 200`
- `0 <= diff <= 10^4`
- `0 <= arr[i] <= 50`
