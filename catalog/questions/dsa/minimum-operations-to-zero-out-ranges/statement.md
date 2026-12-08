A query is a pair `[l, r]`. It stands for the array of every whole number from `l` to `r`, both included.

In one operation, pick two different elements of the array. Divide each of them by 4 and round down, then put both results back in their places. A 0 stays 0.

For each query, find the fewest operations that turn every element of its array into 0. Return the sum of those counts over all queries.

## Constraints

- `1 <= queries.length <= 10^5`
- `queries[i]` is `[l, r]`
- `1 <= l < r <= 10^9`
