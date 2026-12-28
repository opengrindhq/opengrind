You get two integers, `n` and `k`. Arrange the numbers from 1 to `n` in a row, using each number exactly once.

A gap is the absolute difference between two neighbours in the row. The row is good when its gaps take exactly `k` different sizes.

The picture shows one good row for `n = 5` and `k = 2`. Its gaps are 1, 1, 2 and 1, so there are two sizes.

<figure data-figure="question"></figure>

Return one good row. There is always at least one. If several rows are good, any of them is accepted.

## Constraints

- `1 <= k < n <= 10^4`
