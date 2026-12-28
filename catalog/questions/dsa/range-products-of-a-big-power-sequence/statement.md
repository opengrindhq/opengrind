Every whole number from 1 upward has a power list: the powers of two that add up to it, each used at most once, in increasing order. For example, 6 is 2 + 4, so its power list is `[2, 4]`. The number 5 is 1 + 4, so its power list is `[1, 4]`.

Write the power lists of 1, 2, 3 and so on, one after another, to make one long sequence. Its positions start at 0.

<figure data-figure="question"></figure>

You get a list of queries. Each query is `[from, to, mod]`. For each query, multiply the entries at positions `from` through `to`, both included, and take the product modulo `mod`.

Return the results in the order of the queries.

## Constraints

- `1 <= queries.length <= 500`
- `queries[i].length == 3`
- `0 <= from <= to <= 10^15`
- `1 <= mod <= 10^5`
