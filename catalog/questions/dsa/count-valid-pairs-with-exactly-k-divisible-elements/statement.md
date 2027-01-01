You are given an array `arr` of integers, and two integers `k` and `x`.

Take a pair of positions `i < j` with `arr[i] <= arr[j]`. Look at every value from `arr[i]` to `arr[j]`, both ends included. The pair is valid when exactly `k` elements of `arr` have a value in that range and are divisible by `x`.

<figure data-figure="question"></figure>

Elements anywhere in `arr` count, not only those between positions `i` and `j`. Values can repeat, and each copy counts separately.

Return the number of valid pairs. If there are none, return 0.

## Constraints

- `1 <= arr.length <= 1000`
- `1 <= arr[i] <= 10000`
- `0 <= k <= arr.length`
- `1 <= x <= 10000`
