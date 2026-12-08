## Pattern

Two sequences compared position against position, where each answer is built from the answer one step back in both.

## Key insight

A run that ends at a pair of positions is exactly one longer than the run that ended one step earlier, if the two values match. If they don't match, nothing is shared there. So a table of run lengths gives the answer in one pass, and no run is ever rescanned.

## Questions that lead there

1. From every pair of starting positions, how far can a match go? What does checking all pairs cost?
2. If the values at a pair of positions match, what do you know about the pair just before them?
3. If they don't match, what should the run length be there?
4. How much of the table do you need to remember at once?
5. Where in the table is the answer?

## Traps

- **Finding the longest shared subsequence.** Ask whether the values must sit side by side. Let them run `subsequence-trap`.
- **Keeping the old run after a mismatch.** Ask what a broken run is worth. Let them run `stale-run-trap`.
- **Only starting at the front of one array.** Ask whether a shared piece must begin at position 0 in both. Let them run `shift-match`.
- **Reading the last cell instead of the largest.** Ask where a shared piece can end. Let them run `shift-match`, where the best piece ends before the last position of both arrays.

## Prerequisites

- Nested loops over two sequences.
- Writing a table where each cell depends on earlier cells.
- Keeping only the previous row when a table is built one row at a time.
