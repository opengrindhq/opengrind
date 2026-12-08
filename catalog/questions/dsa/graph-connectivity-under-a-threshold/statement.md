There are `n` cities, labelled 1 to `n`. Two different cities `x` and `y` are joined by a road when some integer `z` divides both of them and `z` is greater than `threshold`. Roads run both ways. Two cities are linked when a chain of roads leads from one to the other, directly or through other cities.

For each query `[a, b]`, say whether cities `a` and `b` are linked. Return one boolean per query, in the same order as the queries.

## Constraints

- `2 <= n <= 10^4`
- `0 <= threshold <= n`
- `1 <= queries.length <= 10^5`
- `queries[i].length == 2`
- `1 <= a, b <= n` for each query
- `a != b` for each query
