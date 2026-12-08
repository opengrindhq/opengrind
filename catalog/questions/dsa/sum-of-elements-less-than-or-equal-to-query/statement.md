You are given an array `arr` of `n` integers and an array `queries` of `q` integers. The elements of `arr` are in no particular order.

For each value `x` in `queries`, find the sum of every element of `arr` that is less than or equal to `x`. Equal values count. If no element qualifies, the sum is 0.

Return one answer per query, in the same order as `queries`. Answers can be negative and can be larger than a 32-bit integer can hold.

## Constraints

- `1 <= n <= 100000`
- `1 <= q <= 100000`
- `-10^9 <= arr[i] <= 10^9`
- `-10^9 <= queries[i] <= 10^9`
