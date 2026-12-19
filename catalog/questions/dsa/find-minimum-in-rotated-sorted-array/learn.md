## Pattern

Binary search on a rotated sorted list: compare the middle with the last value of the range, and keep the half that must still hold the drop.

## Key insight

The values moved to the front were the biggest, so every value before the drop is bigger than every value after it. A middle above the last value in range is before the drop, so the smallest is after it. A middle below it starts a climb to the end of the range, so nothing after it is smaller.

## Questions that lead there

1. Show `question`. The list was sorted, then its last values moved to the front. What does it look like if you draw each value at its height?
2. Where is the smallest value, compared with the one place the list steps down?
3. How would you find that place with no cleverness at all? Show `scan`, then step through it.
4. How many looks can that take on 5,000 values? What does the question ask for instead?
5. Show `one-drop`. Which values are above the last value, and which are at or below it?
6. So if you look at the middle, what does comparing it with the last value tell you about where the drop is?
7. When the middle is below the last value, can it be the smallest? Where should `hi` go?
8. Show `halve`, then step through it. Why does the orange line drop to 1 after the first look?
9. What happens on a list that was never moved?

## Traps

- **Comparing with the first value.** Ask what a list that was never moved looks like to that test. Let them run `full-turn`, then show first-trap and step through it.
- **Moving hi to one before the middle.** Ask whether the middle can be the smallest value. Let them run `min-at-middle`.
- **Returning the value before the drop.** In the scan, ask which side of the drop the smallest value is on.

## Prerequisites

- Binary search on a sorted list, keeping the two ends right as the range shrinks.
- What moving the end of a sorted list to the front does to its order.
