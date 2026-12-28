There are `n` cities, labelled 1 to `n`. A road joins two different cities `x` and `y` when some integer greater than `threshold` divides both of them. Roads run both ways.

Two cities are linked when a chain of roads leads from one to the other, directly or through other cities.

For each query `[a, b]`, say whether cities `a` and `b` are linked. Return one boolean per query, in the order of the queries. The same pair may be asked more than once.

The picture shows the fourth example, where `n` is 12 and `threshold` is 2.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 10^4`
- `0 <= threshold <= n`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `1 <= a, b <= n` for each query
- `a != b` for each query
