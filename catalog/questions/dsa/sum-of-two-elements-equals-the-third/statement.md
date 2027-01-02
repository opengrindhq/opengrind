You are given a list `arr` of `n` integers. Decide whether it holds a triple: three different positions where one of the three values equals the sum of the other two.

<figure data-figure="question"></figure>

The sum can be at any of the three positions, before or after the other two. Values may repeat, and two of the positions may hold the same value. One position can't be used twice.

Return `true` if there is a triple, and `false` otherwise. A list with fewer than three elements has no triple.

## Constraints

- `1 <= n <= 1000`, where `n` is the length of `arr`
- `1 <= arr[i] <= 10000`
