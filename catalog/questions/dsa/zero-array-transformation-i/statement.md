You are given an integer array `nums` and a list `queries`. Each query is `[l, r]`.

A query covers every position from `l` to `r`, both included. You choose any of those positions, or none, and lower the number at each chosen position by 1. One query can't lower the same position twice. The same query can appear more than once, and each one counts.

Return `true` if using all the queries can bring every number in `nums` to exactly 0, and `false` otherwise.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `nums` has 1 to 100,000 numbers, each from 0 to 100,000.
- There are 1 to 100,000 queries.
- `0 <= l <= r < nums.length`
