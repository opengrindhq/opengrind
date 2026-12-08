## Pattern

Walk the list once: climb to the peak, then descend, and check where you end up.

## Key insight

A mountain has exactly one climb and one descent. The first place the climb stops is the only possible peak. After that, one check of the descent decides the answer.

## Questions that lead there

1. Where can the peak sit, and what does that rule out?
2. If you climb from the left while values rise, where do you stop?
3. What must be true at the stop point for it to be a peak?
4. From that point, what must the values do until the end?
5. What does a repeated value do to the climb or the descent?

## Traps

- **Trusting the highest value.** Ask: "Does knowing where the highest value sits tell you how the values beside it behave?" Let them run `zigzag-trap`.
- **Allowing flat steps.** Ask: "What does a repeated value do to the rule about rising?" Let them run `plateau-top`.

## Prerequisites

- Walking a list with an index.
- Comparing each value with its neighbour.
