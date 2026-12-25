You are given an array `arr` of `N` integers. Positions start at 1. Then `Q` operations are applied, in the order they come.

Implement the class `ProgressionArray`:

- `ProgressionArray(arr)` stores the starting numbers.
- `update(l, r, val)` adds an amount to each cell from position `l` to position `r`. Position `l` gets `val`, position `l + 1` gets `val + 1`, position `l + 2` gets `val + 2`, and so on up to position `r`. It returns nothing.
- `range_sum(l, r)` returns the sum of the cells from position `l` to position `r`, both included. It uses the values after every earlier update.

Updates and sums can be mixed in any order. Visiting the cells one by one is too slow, because `N` and `Q` can both reach 100,000.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 10^5`
- `1 <= Q <= 10^5`
- `1 <= l <= r <= N`
- `0 <= val <= 10^6`
- `0 <= arr[i] <= 10^6`
- Every `range_sum` answer, and the sum of the first `p` cells at any moment for any `p`, is below 2^53.
