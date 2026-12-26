You are given an array `arr` of `n` integers, in no particular order, and an array `queries` of `q` integers. Both can hold negative and repeated values.

For each query, find the sum of every value in `arr` that is less than or equal to the query. A value that appears more than once is added each time. If no value is small enough, the sum is 0.

<figure data-figure="question"></figure>

Return one sum for each query, in the same order as `queries`. A sum can be negative, and it can be too large for a 32-bit integer.

## Constraints

- `1 <= n <= 100000`
- `1 <= q <= 100000`
- `-10^9 <= arr[i] <= 10^9`
- `-10^9 <= queries[i] <= 10^9`
