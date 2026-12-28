You are given a list of `queries`. Each query is a list `[A, B, K]` of three integers, with `A <= B`.

For each query, find the smallest integer `P` from `A` to `B` such that at least `K` of the integers from `A` to `P` are prime. Both ends of each range count. If there is no such `P`, the answer to the query is -1.

A prime is an integer greater than 1 that only 1 and itself divide evenly.

The picture below shows the only query of the first example.

<figure data-figure="question"></figure>

Return a list with one answer per query, in the order of the queries.

## Constraints

- `1 <= Q <= 100,000`, where `Q` is the number of queries
- `1 <= A <= B <= 1,000,000`
- `1 <= K <= 1,000,000`
