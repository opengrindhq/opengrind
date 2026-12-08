## Pattern

Group items that look the same under a change that affects them all alike.

## Key insight

A set of column flips applies to every row in the same way. A row becomes constant exactly when its flipped cells are all equal. So the rows that can be constant together are the ones that have the same shape, once you account for the fact that flipping every cell of a row keeps it constant. Measure each row against its first cell, and rows with the same measure form one group.

## Questions that lead there

1. How many sets of flips does a brute force try when there are 300 columns?
2. If a set of flips makes one row all 0s, what must the flips look like?
3. Under those same flips, which other rows are constant?
4. Could a row and its complement ever be constant together? Why?
5. If you measure every row against its own first cell, what do rows that can share flips have in common?
6. Once every row has a label, what is the answer?

## Traps

- **Only identical rows.** Ask: "Can a row of all 0s and a row of all 1s both be constant after the same flips?" Let them run `complement-trap`.
- **Only the first row.** Ask: "What if the best flips make some other row constant?" Let them run `first-row-trap`.
- **One column.** Every row of a single column is constant, whatever it holds. Ask: "In a grid of one column, can a 0 row and a 1 row count together?" Let them run `one-column-tall`.

## Prerequisites

- Grouping items with a hash table.
- Reading a 2D grid row by row.
