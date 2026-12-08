## Pattern

Matrix validation using per-row and per-column duplicate detection.

## Key insight

Since all matrix entries are constrained between `1` and `n`, any row or column of length `n` covers all integers in `{1, ..., n}` if and only if it has zero duplicate values. A boolean array or hash set per row and per column completely determines validity.

## Questions that lead there

1. If a row of length `n` contains only values from `1` to `n`, what is the necessary and sufficient condition for it to contain all values from `1` to `n`?
2. Can a matrix have every row valid while some column has duplicate entries?
3. How can you traverse both row `i` and column `i` in a single iteration over `i`?
4. What data structure gives `O(1)` duplicate checking for values bounded by `n`?

## Traps

- **Only checking rows:** Validating rows alone misses invalid column configurations, as caught in `col-duplicates-trap`.
- **Enforcing extra diagonal rules:** The problem requires only rows and columns to contain 1 to n; matrices with repeated diagonal entries can still be completely valid, as tested in `repeated-diagonal-trap`.
- **Trusting the sums.** Checking that each line adds up to n(n+1)/2 accepts lines with repeats that happen to balance out, as in `sums-match-values-wrong`.

## Prerequisites

- 2D array traversal (row-major and column-major).
- Using sets or boolean frequency arrays for duplicate detection.
