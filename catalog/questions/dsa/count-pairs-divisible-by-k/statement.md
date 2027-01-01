You are given a list of integers `arr` and a positive integer `k`.

Count the pairs of positions `i < j` where `arr[i] + arr[j]` is a multiple of `k`.

<figure data-figure="question"></figure>

Values can repeat. Equal values at different positions make separate pairs. A position never pairs with itself. If no pair fits, return 0.

Return the number of pairs. It can be larger than a 32-bit integer holds.

## Constraints

- `2 <= arr.length <= 200000`
- `1 <= k <= 10^9`
- `0 <= arr[i] <= 10^9`
