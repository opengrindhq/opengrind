## Pattern

Many updates to ranges of a row, and the question is only what the row looks like at the end.

## Key insight

A range update changes only its two edges in a row of changes. Walking that row with a running total gives the change at every cell.

## Questions that lead there

1. How many cells does one update change? What if there are ten thousand updates?
2. Which cells see a change when a range starts? Which cell sees it stop?
3. If you record the change at the start and the stop, what do you have to do to read the row back?
4. Does the order of the updates matter? Why, or why not?

## Traps

- **Stopping the change at the last cell.** The change has to be undone just past the range. Let them run `end-trap`.
- **Setting cells instead of adding to them.** Ranges can overlap. Let them run `overlap-trap`.

## Prerequisites

- Summing a list as you walk it.
- Working out what a range covers, with both ends included.
