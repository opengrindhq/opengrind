A binary matrix has two rows and as many columns as `colsum` has entries. Every cell holds a 0 or a 1. The top row adds up to `upper`, the bottom row adds up to `lower`, and column `i` adds up to `colsum[i]`.

Build any matrix that fits these sums. Return it as a list of two rows, top row first. If no matrix fits, return an empty list. More than one matrix can be right.

## Constraints

- `1 <= colsum.length <= 10^5`
- `0 <= upper <= colsum.length`
- `0 <= lower <= colsum.length`
- `0 <= colsum[i] <= 2`
