## Pattern

Guess an answer and check it by counting. Each check is a count against a threshold.

## Key insight

A higher `h` asks more of the papers, so if `h` passes, every smaller `h` passes too. The answer is the largest `h` that passes. Counts above the number of papers never change the answer, so they can be squeezed down.

## Questions that lead there

1. If the answer were 4, how many papers would need at least 4 citations? How would you count them?
2. If `h` passes, does `h - 1` pass too? Why?
3. With 7 papers, what is the largest `h` that is even possible?
4. Does a paper with 500 citations need its exact count when there are only 7 papers?
5. Can you fill a tally of how many papers reach each level in one pass?

## Traps

- **Only cited values.** Ask whether the answer must be a count that some paper has. Let them run `gap-value`.
- **Capping one short.** Ask what happens when every paper has more citations than there are papers. Let them run `triple-seven`.

## Prerequisites

- Counting items that pass a threshold.
- Why a check that gets harder as the target grows lets you stop at the first success.
