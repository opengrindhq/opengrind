You get a list of `N` integers, `arr`, and `Q` queries. Positions are numbered from 0.

Each query is a pair `l` and `r`. A subarray is a run of neighbouring values. For each query, find the largest sum of a subarray that lies entirely inside positions `l` to `r`, both included.

The subarray must hold at least one value. So if every value in the range is negative, the answer is the largest of them, not 0.

Return one answer per query, in the order of the queries. An answer may not fit in 32 bits.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
- `0 <= l <= r < N` for every query
