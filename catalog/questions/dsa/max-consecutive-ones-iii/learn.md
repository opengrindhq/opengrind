## Pattern

Keep a stretch that can still be fixed, and slide its two ends forward.

## Key insight

The right end always moves forward. The left end moves only when the stretch holds too many zeros, and it never needs to move back. Each element enters the stretch once and leaves at most once, so the whole pass is linear.

## Questions that lead there

1. For one stretch, how do you count its zeros?
2. When a stretch has more zeros than k, which end could you move to fix it?
3. If the left end moves, does the right end ever need to go back?
4. What must be true of the stretch each time you measure it?
5. When you move the left end past a zero, what changes in your count?

## Traps

- **Restarting the stretch.** Ask: "Could the best stretch begin before the zero that broke this one?" Let them run `restart-trap`.
- **Turning the first zeros.** Ask: "Is the first zero always the best one to turn?" Let them run `first-zeros-trap`.

## Prerequisites

- Walking a list with two indices.
- Counting matching items as you move through a list.
