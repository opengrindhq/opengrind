## Pattern

Give each item a label that says what it needs, then count the items under each label in a hash table.

## Key insight

Only two sets of flips make a row constant: the columns where it holds 1, or all the others. One of the two leaves the first column alone. That set is the row's label, and rows can count together exactly when their labels are the same.

## Questions that lead there

1. Show `question`. If you flip a column to help one row, what happens to the other rows?
2. How would you find the answer with no cleverness at all? Show `every-set`, then step through it.
3. How many sets of flips are there for 300 columns?
4. Look at the finished table. How many times did each row turn green, and under which flips?
5. Of those two sets of flips, how many leave the first column alone? How can you read that set off the row?
6. When can two rows count together? Show `compare`, then step through it.
7. Which work is done again and again there? What could you write down once for each row?
8. With one label per row, what is the answer? Show `count-labels`, then step through it.
9. Why does a row get the same label as its opposite?

## Traps

- **Counting only identical rows.** Ask: "Can one row be all 0s and another all 1s after the same flips?" Let them run `complement-trap`.
- **Using only the first row's flips.** Ask: "What if the best flips leave the first row mixed?" Let them run `first-row-trap`.
- **Comparing raw values in a grid of one column.** Ask: "With one column, can a 0 row and a 1 row count together?" Let them run `one-column-tall`.

## Prerequisites

- Counting with a hash table.
- Reading a grid row by row.
- XOR of two bits: 1 when they differ, 0 when they match.
