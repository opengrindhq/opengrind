A peak is an element that is greater than both of its neighbours. The two end positions of an array never count as peaks, since one of their neighbours is missing.

You get an integer array `nums` and a list of queries. Each query is one of two kinds:

- `[1, l, r]`: count the peaks in the part of `nums` from index `l` to index `r`, both included. A peak in that part must have both neighbours inside the part, so the first and the last index of the part never count.
- `[2, index, val]`: set `nums[index]` to `val`.

Return the answers to the queries of the first kind, in the order they appear.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i][0]` is 1 or 2.
- For a query `[1, l, r]`: `0 <= l <= r <= nums.length - 1`.
- For a query `[2, index, val]`: `0 <= index <= nums.length - 1` and `1 <= val <= 10^5`.
