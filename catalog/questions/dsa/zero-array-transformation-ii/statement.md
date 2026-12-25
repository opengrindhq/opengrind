You are given an integer array `nums` and a list `queries`. Each query is `[l, r, val]`.

Queries are used in order, starting with the first. A query lowers every position from `l` to `r`, both included, by an amount from 0 to `val`. You choose the amount, and it can differ from one position to the next.

Return the smallest `k` such that the first `k` queries can bring every element of `nums` to exactly 0. If `nums` is already all zeros, `k` is 0. If even all the queries are not enough, return `-1`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `nums` has 1 to 100,000 elements, each from 0 to 500,000.
- There are 1 to 100,000 queries.
- `0 <= l <= r < nums.length`
- `val` is from 1 to 10.
