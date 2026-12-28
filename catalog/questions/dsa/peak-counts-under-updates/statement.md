You get an integer array `nums` and a list of queries.

A **peak** is a value greater than both of its neighbours. The value just before it and the value just after it must both exist and both be smaller.

Each query is one of two kinds:

- `[1, l, r]`: count the peaks in the part of `nums` from index `l` to index `r`, both included. Only values in that part are neighbours, so the part's first and last values never count.
- `[2, index, val]`: set `nums[index]` to `val`. Later queries see the new value.

Return the answers to the counting queries, in the order they appear.

The picture shows the first example. The second count covers the same range, but one value has changed.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i][0]` is 1 or 2.
- For a query `[1, l, r]`: `0 <= l <= r <= nums.length - 1`.
- For a query `[2, index, val]`: `0 <= index <= nums.length - 1` and `1 <= val <= 10^5`.
