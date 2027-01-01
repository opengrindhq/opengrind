## Pattern

One pass over a grid, comparing each cell with its neighbours in fixed directions and stopping at the first broken rule.

## Key insight

Each rule is about two cells that touch. If every cell looks only down and to the right, every touching pair is compared exactly once. Equality passes down a column by itself, so cells further apart never need comparing.

## Questions that lead there

1. Show `question`. Say the two rules for the orange cell. Which cell does each one mention?
2. If every cell equals the one below it, what can you say about a whole column?
3. How would you test that with no cleverness at all? Show `every-pair`, then step through it.
4. The top cell equals the middle one, and the middle equals the bottom. Did the orange pair tell us anything new?
5. So how many comparisons does one cell need? Why doesn't it have to look up or left?
6. Which cells have no cell below? Which have none to the right? Show `walk` at its start, then step through it.
7. A cell in the last column skips one rule. Does it skip the other? Show `column-breaks`.
8. How many side-by-side pairs does a row of three cells have? Show `one-pair-short` and ask what the loop never read.

## Traps

- **Stopping both loops one short.** It stays inside the grid, but the last column never looks down, and a grid of one row is never checked at all. Let them run `one-cell-breaks-bottom`.
- **Leaving out the last pair in a row.** Ask which pairs a row of three cells has. Let them run `last-pair-equal`.
- **Asking for a row with no repeats.** Ask whether the two 3s in 3, 5, 3 touch. Let them run `stripes`.
- **Swapping the two rules.** Ask which direction wants equal cells. Let them run `stripes`.
- **Reading off the grid.** Ask what is below the bottom row. Let them run `lone-cell`.

## Prerequisites

- Two nested loops over a grid, with row and column indices.
- Checking that an index is inside the grid before reading it.
