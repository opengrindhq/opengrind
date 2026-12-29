You get a list `queries`. Each query is a pair `[l, r]`. It stands for the array of every whole number from `l` to `r`, both included.

One operation picks two different elements of the array. Each of them is divided by 4 and rounded down, and the results go back in their places. A 0 stays 0.

<figure data-figure="question"></figure>

For each query, find the fewest operations that turn every element of its array into 0. Return the sum of these counts over all the queries.

## Constraints

- `1 <= queries.length <= 10^5`
- `queries[i]` is `[l, r]`
- `1 <= l < r <= 10^9`
- The answer can be too large for a 32-bit integer.
