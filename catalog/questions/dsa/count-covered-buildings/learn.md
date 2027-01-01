## Pattern

Per-row and per-column min and max: one pass records the two ends of every line, and a second pass tests each item against them.

## Key insight

A building has others to its west and east exactly when it is strictly between the two ends of its row. Columns work the same way, so four numbers settle each building.

## Questions that lead there

1. Show `question`. Pick the building at (3, 3). Which buildings are on its four sides? Do they have to be in the next cell?
2. How would you check one building with no cleverness at all? Show `four-sides`, then step through it.
3. How many comparisons is that for 100,000 buildings? Which work is repeated?
4. Show `two-ends` up to the line through one row. Which of its four buildings fail, and why?
5. Show the two ends. What can you say about every building between them? Now show the last stage.
6. So how many numbers do you need to remember for each row? And for each column?
7. How would you collect them in one pass? Show `record-ends`, then step through it. Why does building (3, 3) change nothing?
8. Could you test each building during that first pass? What might still be missing?
9. What exactly is the test for one building? Show `test-ends`, then step through it.

## Traps

- **Checking only the row.** Three buildings in one row have a middle one with nothing above or below. Let them run `row-only-trap`.
- **Using `<=`.** An end then counts itself. Ask: "What is to the west of the west end?" Let them run `example-3`.
- **Starting the lowest values at 0.** No position is below 1, so they never change. Let them run `border-only`.
- **Looking only at the next cell.** The others may be far away. Let them run `example-4`.

## Prerequisites

- Arrays used to keep one value per row or column.
- Keeping a running minimum and maximum.
