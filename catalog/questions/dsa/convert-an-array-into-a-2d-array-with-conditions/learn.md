## Pattern

Keep a number for each value in a hash map, and use that number as the place where its next copy goes.

## Key insight

The copies of a value fill the rows from the top, one to a row. So the number of copies already placed is the row number for the next copy, and there is no need to search the rows. The value with the most copies sets the number of rows, because its copies can't share.

## Questions that lead there

1. Show `question`. Why isn't one row enough for this list?
2. If a value appears three times, what is the fewest rows it can fit in?
3. How would you find a row for each value with no cleverness at all? Show `search-rows`, then step through it.
4. Could you try only the newest row? Show `last-row-only`, then step through it. Which row did the last 1 miss?
5. Go back to `search-rows`. What does every crossed-out row have in common?
6. If two copies of a value are placed, which rows are they in? So where does the next copy go?
7. What do you need to remember about each value to know that without searching? Show `straight-to-row`, then step through it.
8. When does a new row have to be opened, and could you ever need to open two at once?
9. Show `most-copies`, then step through it. Which column sets the number of rows, and why can't fewer work?

## Traps

- **Trying only the newest row.** Ask: "Could this value fit in an older row?" Let them run `trap-consecutive-runs`.
- **Keeping one copy of each value.** Ask: "Does every element have to be used?" Let them run `trap-keep-one-copy`.
- **Adding one before reading the row number.** Ask: "How many copies are placed before the first one, and which row is that?" The first copy then aims at row 1, which doesn't exist. Let them run `single-one-value`.

## Prerequisites

- Lists of lists, and adding a new empty list to one.
- Maps from a key to a number, and what a lookup costs.
