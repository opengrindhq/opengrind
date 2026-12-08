## Pattern

Grouping grid elements by a geometric coordinate invariant (`row - col`), sorting each group, and writing the values back.

## Key insight

A top-left to bottom-right diagonal steps from `(r, c)` to `(r + 1, c + 1)`. The difference `r - c` is constant along the entire diagonal. Using `r - c` as a bucket key isolates each diagonal in linear time before sorting.

## Questions that lead there

1. What mathematical property is shared by all cells on the same down-right diagonal?
2. How many distinct diagonals exist in an `m x n` grid?
3. Can two cells on different diagonals share the same `r - c` value?
4. If you group elements by `r - c`, does sorting each group independently produce the correct result?
5. How can you write the sorted values back into the grid without re-sorting or searching?

## Traps

- **Targeting anti-diagonals.** Grouping by `r + c` instead of `r - c` gathers diagonals running from top-right to bottom-left. Caught by `anti-diagonal-trap`.
- **Sorting in reverse order.** Popping from a list sorted in ascending order produces descending values in the grid. Caught by `descending-trap`.
- **Assuming the grid is square.** Looping both indices up to the row count skips or overruns cells in a wide or tall grid. Caught by `typical-wide` and `typical-tall`.

## Prerequisites

- Two-dimensional arrays and matrix traversal.
- Hash maps or array-of-lists grouping.
- In-place vs auxiliary array updates.
