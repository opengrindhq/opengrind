## Pattern

Count each row, then rank the rows by count with the index as the tie-break.

## Key insight

Each row is a block of 1s followed by 0s. So a row's count is the position where the 1s stop. A search finds that position without reading every cell, and ranking is then a single sort on (count, index).

## Questions that lead there

1. How would you count the guards in one row?
2. Where are the guards in each row? Does that tell you anything about where to look?
3. Once every row has a count, what should happen when two rows tie?
4. Could you find the stopping point of the 1s faster than checking each cell?
5. A row full of guards has no empty post. Where does your search end then?

## Traps

- **Ignoring the index tie-break.** Ask: "When two rows have the same count, which one is weaker?" Let them run `tie-far-apart`.
- **Miscounting a full row.** Ask: "How many guards does a row of all 1s have?" Let them run `full-row-trap`.

## Prerequisites

- Arrays and two-dimensional grids.
- Sorting with a custom key.
- Binary search over a sorted array.
