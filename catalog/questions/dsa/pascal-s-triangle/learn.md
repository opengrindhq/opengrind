## Pattern

Build the answer one row at a time, where each row depends only on the row before it.

## Key insight

Every entry in a row depends on two entries of the row above. If you finish one row before starting the next, each value is computed from settled numbers.

## Questions that lead there

1. What do the first and last entries of every row have in common?
2. How many entries does row 5 have, and how many does row 6 have?
3. Which two entries of the row above does an inner entry depend on?
4. If you update a row in place from left to right, which value does each entry read?
5. Would reading from a row that is still being changed give the right answer?

## Traps

- **Updating one list in place from left to right.** Ask which value an inner entry reads from its left neighbour. Let them run `in-place-trap`.

## Prerequisites

- Lists of lists and building one list per row.
- Simple dynamic programming: a value computed from values already known.
