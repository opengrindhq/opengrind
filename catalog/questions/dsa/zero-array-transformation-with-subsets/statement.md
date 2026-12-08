You are given an array `nums` of `n` integers and a list `queries`, where `queries[i] = [l, r, val]`. The queries are used in order, and each one can be used only once.

Using the query `[l, r, val]` means choosing any subset of the positions from `l` to `r`, inclusive, and lowering each chosen position by exactly `val`. Positions that are not chosen keep their values. A position can be lowered by several queries.

The array is a zero array when every element is 0. Return the smallest number `k` such that the first `k` queries, with their subsets chosen well, can turn `nums` into a zero array. Return 0 if `nums` is already a zero array, and -1 if no such `k` exists.

## Constraints

- `1 <= n <= 10`, where `n` is the length of `nums`
- `0 <= nums[i] <= 1000`
- `1 <= queries.length <= 1000`
- `queries[i] = [l, r, val]`
- `0 <= l <= r < n`
- `1 <= val <= 10`
