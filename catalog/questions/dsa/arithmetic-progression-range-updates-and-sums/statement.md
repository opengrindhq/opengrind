You are given an array `arr` of `N` integers. Positions are 1-based. Then you apply `Q` operations in the order they come.

`update(l, r, val)` adds an amount to each cell from position `l` to position `r`. Position `l` gets `val`, position `l + 1` gets `val + 1`, position `l + 2` gets `val + 2`, and so on up to position `r`. So each cell in the range gets a little more than the cell before it. Nothing is returned.

`range_sum(l, r)` returns the sum of the cells from position `l` to position `r`, both included, using the values after every earlier update.

Build the object from the starting array `arr`. Then answer each `range_sum` with the current values. Walking the cells one by one is too slow here, because `N` and `Q` can both reach 100,000.

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `1 <= l <= r <= N`
- `0 <= val <= 10^6`
- `0 <= arr[i] <= 10^6`
- Every `range_sum` answer, and the sum of the first `p` cells at any moment for any `p`, is below 2^53.
