## Pattern

Dynamic programming over two strings, where each cell extends the cell diagonally before it.

## Key insight

A shared run ending at a pair of letters is one longer than the shared run ending just before both letters, if the two letters match. If they differ, no shared run can end there. So one table of run lengths, filled one cell at a time, finds every shared run.

## Questions that lead there

1. Pick one letter from each string. When is a one-letter shared piece possible?
2. For a two-letter shared piece, what must be true about the letter before it, in both strings?
3. If the two current letters differ, can any shared piece end here?
4. If they match, how does the length here relate to the cell just up and to the left?
5. Do you need the whole table, or only the row above?

## Traps

- **Confusing substring with subsequence.** Ask whether the shared letters must sit next to each other. Let them run `lcs-trap`.
- **Lining the strings up.** Ask where the shared piece may start in each string. Let them run `aligned-trap`.

## Prerequisites

- Two-dimensional tables filled row by row.
- Comparing strings letter by letter.
