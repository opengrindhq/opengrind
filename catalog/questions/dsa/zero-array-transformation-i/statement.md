You are given an array `nums` of length `n`, and a list `queries` where `queries[i] = [l, r]`.

The queries are applied one after another, in the order given. For each query, you choose any set of positions from `l` to `r`, both included, and lower the value at each chosen position by one. You may choose no positions for a query, and a query can never lower the same position twice.

Return `true` if the queries can be applied so that every value in `nums` ends at zero, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `0 <= l <= r < nums.length`
