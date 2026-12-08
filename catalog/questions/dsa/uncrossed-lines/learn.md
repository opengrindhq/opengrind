## Pattern

Compare two sequences prefix by prefix, where each cell takes its answer from the cells just before it.

## Key insight

Look at the last number of each row. If they match, joining them is never worse. If they differ, the answer is the better of dropping one of them. Every cell only needs its three neighbours above and to the left.

## Questions that lead there

1. Work out the answer for two rows of one number each, then for a short top row against a short bottom row.
2. For a pair of prefixes, what are the only two things you can do with the last numbers?
3. If the last numbers match, why is it safe to join them?
4. If they differ, which earlier answers do you need?
5. Can you store only the last row, and what must you remember from the row before?

## Traps

- **Joining the first match.** Ask: "Could skipping this match leave room for three lines instead of two?" Let them run `greedy-trap`.
- **Only the diagonal.** Ask: "If the last numbers differ, where else could the best answer come from?" Let them run `swapped-pair-trap`.
- **Repeats of one number.** Ask: "Can one number belong to two lines?" Let them run `repeat-on-one-side`.

## Prerequisites

- Two-dimensional tables built one row at a time.
- Comparing two sequences by their prefixes.
- Why a greedy choice is safe only with an argument for it.
