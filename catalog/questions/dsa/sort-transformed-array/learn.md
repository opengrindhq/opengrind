## Pattern

Fill the answer from its largest or smallest end, walking inward from both ends of a sorted input.

## Key insight

The curve turns at one point. Outside that turn its results only rise or only fall, so the next result to place is always at one of the two ends. The sign of `a` decides which end, and which side of the output to fill.

## Questions that lead there

1. The input is already sorted. Which inputs can give the largest or the smallest result?
2. What shape does the curve have, and where does it turn?
3. If the curve opens downward, where are its smallest results?
4. Once you place one result, which pointer should move?

## Traps

- **Ignoring the sign of a.** Ask which end holds the largest result when the curve opens downward. Let them run `trap-concave-ends`.
- **Keeping the input order.** Ask whether a curve keeps the order of its inputs. Let them run `trap-no-sort`.
- **Equal ends.** Ask what should happen when the two ends give the same result, and whether either one can go first. Let them run `trap-equal-ends`.

## Prerequisites

- Sorted arrays, and what it means for an array to be sorted in ascending order.
- How a quadratic curve behaves on each side of its turn.
