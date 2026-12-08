You get two whole numbers, `n` and `k`. Arrange the numbers from 1 to `n` in a row, using each number exactly once.

Look at the gap between each pair of neighbours in the row. A gap is the absolute difference of the two numbers. The row is good when its gaps take exactly `k` different sizes.

Return one good row. If several rows work, any of them is accepted.

## Constraints

- `1 <= k < n <= 10^4`
