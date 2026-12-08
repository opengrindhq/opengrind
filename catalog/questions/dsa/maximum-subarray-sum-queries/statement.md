You get an array of `N` integers and `Q` queries. Positions are numbered from 0. Each query is a pair `l` and `r`. For each query, find the largest sum of a contiguous subarray that lies entirely inside positions `l` to `r`, both included.

The subarray must contain at least one value. So if every value in the range is negative, the answer is the largest single value there. Answers can be larger than 32 bits.

Return one answer per query, in the same order as the queries.

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
- `0 <= l <= r < N` for every query
