## Pattern

Fix two rows so the grid becomes one line of numbers, then count runs on that line with running totals and a hash map.

## Key insight

With the top and bottom rows fixed, each column adds up to one number, and a block is a run of those numbers. A run's sum is the running total at its end minus the running total before it. So one lookup, for the current total minus the target, counts every block that ends at this column.

## Questions that lead there

1. Show `question`. Which blocks add up to 3?
2. How would you count them with no cleverness? How could stored totals give a block's sum in four lookups? Show `every-block`, then step through it.
3. Why does the corner go back once?
4. About how many blocks does a 100 by 100 grid have?
5. Suppose the grid had only one row. What would a block be then?
6. Now fix a top row and a bottom row. What does each column between them give you? Show `one-line`, then step through it.
7. When the bottom row moves down by one, what has to be added to the line?
8. On the line 1, -1, 3, what is the running total after each number? What was it before the 3?
9. If the running total is 3 and the target is 3, what must the total before a block have been?
10. How could you know how many times that total came up without looking back? Show `one-look`, then step through it.
11. At the last column of both rows, why does one look count two blocks?
12. Why does each pair of rows need a new table?

## Traps

- **Forgetting the empty start.** Ask: "What was the running total before the first column?" Let them run `one-cell-hit`.
- **Remembering a total only once.** Ask: "If two earlier starts have the same running total, how many blocks do they make?" Let them run `negative-cancel`.
- **Skipping blocks inside one row.** Ask: "Can the top and bottom rows be the same row?" Let them run `one-row-hit`.
- **Keeping the table from the last pair of rows.** Ask: "Does a total from another line belong to this block?" Let them run `example-1`.
- **Counting the new total before the lookup.** With target 0, each column then finds its own total. Let them run `zero-block`.

## Prerequisites

- Running totals along a line of numbers.
- A hash map from a key to a count.
