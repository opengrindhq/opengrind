## Pattern

Scan every cut point in a line, and answer each cut with a flag from each side.

## Key insight

For any cut point the removals are forced: every 0 before the cut and every 1 from the cut on. The answer is true when one cut has no two forced removals side by side. Two passes, one from each side, record that for every cut at once.

## Questions that lead there

1. Picture the finished string. Where does its boundary between 1s and 0s fall in the original?
2. For that boundary, which characters are forced out?
3. When would two forced characters sit side by side?
4. Can you check that for every boundary without rebuilding the list each time?
5. Which boundaries can never work?
6. What does a flag from the left and a flag from the right tell you about one boundary?

## Traps

- **Stopping at the first 0 before a 1.** Ask whether one removal could fix it. Let them run `zero-one-zero-trap`.
- **Only trying the two extreme cuts.** Ask whether the cut has to sit at an end. Let them run `ends-only-trap`.
- **Forgetting that a run of zeros cannot all be removed.** Ask what happens to three zeros in a row. Let them run `zeros-stacked-trap`.

## Prerequisites

- Arrays and index arithmetic.
- Two passes over an array, one from each end.
