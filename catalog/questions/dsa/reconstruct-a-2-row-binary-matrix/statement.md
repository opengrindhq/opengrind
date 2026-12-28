A matrix has two rows and one column for each entry of `colsum`. Every cell holds a 0 or a 1. You only know the sums:

- the top row adds up to `upper`,
- the bottom row adds up to `lower`,
- column `i` adds up to `colsum[i]`.

<figure data-figure="question"></figure>

Return a matrix with these sums, as a list of two rows with the top row first. If several fit, return any of them. If none fits, return an empty list.

## Constraints

- `1 <= colsum.length <= 10^5`
- `0 <= upper <= colsum.length`
- `0 <= lower <= colsum.length`
- `0 <= colsum[i] <= 2`
