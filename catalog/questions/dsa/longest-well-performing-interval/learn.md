## Pattern

Turn the problem into running totals, then find the best pair of positions where the later total is higher than the earlier one.

## Key insight

An interval is good when its total is positive, and that total is the difference between two running totals. An earlier start with a lower total than a later one always does at least as well. So only the new lows matter as starts, and a stack keeps them in order while the ends are scanned.

## Questions that lead there

1. How would you score one day so that a well-performing interval has a positive total?
2. How do you get the total of any interval from two numbers?
3. For one end, which earlier starts could be the best ones?
4. If a later start has a higher total than an earlier start, can it ever be better?
5. How would you keep the candidate starts in order, so the ones you need are at hand?
6. When the end total is above a start's total, can that start still be useful for a later end?

## Traps

- **Requiring equal counts.** Ask whether a list with two tiring days and one resting day counts. Let them run `balanced-trap`.
- **Shrinking the window from the left.** Ask whether a window that fails now can become good later. Let them run `window-trap`.
- **Boundary hours.** Ask whether exactly 8 hours is tiring. Let them run `single-rest`.

## Prerequisites

- Running totals, and how a difference of two totals gives a segment total.
- Stacks, and how popping works in a single pass.
