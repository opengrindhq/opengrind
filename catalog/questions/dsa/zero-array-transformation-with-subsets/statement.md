You are given an integer array `nums` and a list `queries`. Each query is `[l, r, val]`.

Queries are used in order, starting with the first, and each one is used once. For each query, you choose any of the positions from `l` to `r`, both included. You may choose all of them, some, or none. Every position you choose goes down by exactly `val`. The others keep their values.

Return the smallest `k` such that the first `k` queries can bring every element of `nums` to exactly 0. If `nums` is already all zeros, `k` is 0. If even all the queries are not enough, return `-1`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `nums` has 1 to 10 elements, each from 0 to 1,000.
- There are 1 to 1,000 queries.
- `0 <= l <= r < nums.length`
- `val` is from 1 to 10.
