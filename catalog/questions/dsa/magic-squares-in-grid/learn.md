## Pattern

A fixed-size window slid over a grid, with a cheap test at each position.

## Key insight

Nine distinct values from 1 to 9 always add to 45, so a magic square has to total 15 on every line. Checking the values first means the line sums are only a last check, not the main work.

## Questions that lead there

1. How many 3 by 3 blocks does a 10 by 10 grid have?
2. What must be true of the nine values in a magic square? How many times can each one appear?
3. If the nine values are 1 to 9, what must each line add to?
4. Which lines of the block must be checked?
5. What is the fastest way to test the values before adding anything up?

## Traps

- **Ignoring the values.** Ask: "Could every line add to 15 with repeated numbers?" Let them run `all-fives`.
- **Leaving out a diagonal.** Ask: "Are the two diagonals part of the square's rule?" Let them run `diagonal-trap`.
- **Checking only that the values differ.** Ask: "Is every block with nine different values and equal lines a magic square here?" Let them run `range-trap`.
- **Stopping one window short.** Ask: "How many windows does a grid of exactly three rows have?" Let them run `block-off-by-one`.

## Prerequisites

- Two-dimensional arrays and index arithmetic.
- Checking whether a set of values is a permutation of a range.
