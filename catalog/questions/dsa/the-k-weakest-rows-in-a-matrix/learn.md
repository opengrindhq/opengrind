## Pattern

Binary search inside each row for its count, then one sort by count and index.

## Key insight

In every row the 1s come before the 0s, so one cell in the middle settles a whole side of the row. The count is the place where the 1s stop. A pair of (count, index) then holds both rules of the ranking.

## Questions that lead there

1. Show `question`. How do you decide which of two rows is weaker? What if their counts are the same?
2. What is the simplest way to get the weakest row, then the next one? Show `pick-each-round`, then step through it.
3. Which work is done again in every round? Does a row's count ever change?
4. Once every row has one count, how do you put both ranking rules into one sort? Show `count-and-rank`, then step through it.
5. Do you have to read every cell to count a row? Where do its 1s stand?
6. Say the middle cell of a row is 1. What do you know about the cells to its left? And if it is 0?
7. Which cell should you read next? Show `halve-each-row`, then step through it.
8. A full row has no 0. Where must the search be able to end?
9. How many reads does a row of 100 cells need?

## Traps

- **Turning the tie rule around.** Ask: "When two rows have the same count, which one is weaker?" Let them run `tie-far-apart`.
- **Miscounting a full row.** Ask: "The search starts with the end at the last cell. What does it return for a row of all 1s?" Let them run `full-row-trap`.
- **Dropping the middle cell on a 0.** Ask: "The middle cell is 0 and the end moves to just before it. Could the count be exactly that middle position?" Let them run `losing-guards`.

## Prerequisites

- Grids, and a loop over rows and cells.
- Sorting with a key of two parts.
- Binary search on one sorted list.
