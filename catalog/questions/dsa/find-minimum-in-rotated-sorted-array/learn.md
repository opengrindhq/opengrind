## Pattern

Compare the middle with one end, and keep only the half that must still hold the answer.

## Key insight

A list that was moved has exactly one drop, and the smallest value sits right after it. A list moved all the way round has no drop, and its first value is the smallest. Comparing the middle with the value at the high end tells you which side of the middle the drop is on, so half of the list can be dropped at every step.

## Questions that lead there

1. If the list had never been rotated, where would the smallest value be? And if it had been rotated, where would the drop be?
2. Which value is the reference for telling the two cases apart, the first or the last?
3. If the middle is larger than the last value, what do you know about the values to its left?
4. If the middle is not larger than the last value, can the middle itself be the smallest?
5. Which positions can you move to, so that the answer is never thrown away?
6. When do the two positions meet, and what do you return?

## Traps

- **Comparing with the first value.** Ask what a list that was never rotated looks like to this test. Let them run `full-turn`.
- **Dropping the middle.** Ask whether the middle can be the smallest value. Let them run `min-at-middle`.

## Prerequisites

- Ascending order and what a rotation does to it.
- Halving a range by a comparison, and keeping the boundaries correct as it shrinks.
