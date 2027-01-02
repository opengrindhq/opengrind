## Pattern

Fix two rows so the grid becomes one line of numbers, then find the widest zero-sum run on that line with running totals and a hash map.

## Key insight

When a running total comes up again, the columns added since then sum to 0. Keeping the first time each total came up gives the widest run, and the number of rows multiplies it into an area.

## Questions that lead there

1. Show `question`. Can you find a block that sums to 0? Can you find a larger one?
2. Suppose the grid had only one row. What would a block be then?
3. Now fix a top row and a bottom row. What does each column between them give you? Show `one-line`, then step through it.
4. When the bottom row moves down by one, what has to be added to the line?
5. How would you find the widest run that sums to 0 with no cleverness? Show `every-start`, then step through it.
6. In that picture, which numbers get added up again and again?
7. On the line 3, 2, -2, 0, what is the running total after each number?
8. The total is 3 after one column and 3 again after three. What do the columns in between sum to?
9. What should we write down at each column, so we never have to look back? Show `first-time`, then step through it.
10. The total 3 comes up three times on that line. Which one do we measure from, and why? Show `latest-time` to see the other choice go wrong.
11. What is the total before any column, and why must the table hold it?
12. Why does each pair of rows need a new table?

## Traps

- **Overwriting the first time a total came up.** Ask: "Which earlier moment gives the widest run?" Let them run `latest-position-trap`.
- **Forgetting the total 0 before the first column.** Ask: "What does a run from the first column match with?" Let them run `example-1`.
- **Stopping at the first 0 from a start.** Ask: "Can the sum come back to 0 later?" Let them run `example-4`.
- **Keeping the table from the last pair of rows.** Ask: "Does a total from another line belong to this one?" Let them run `positive-3x3`.
- **Comparing widths, not areas.** Ask: "Can a narrower block be larger?" Let them run `column-negatives`.

## Prerequisites

- Running totals along a line of numbers.
- A hash map from a key to a position.
