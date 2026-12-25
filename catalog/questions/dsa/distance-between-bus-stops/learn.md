## Pattern

A loop gives two ways between any two points. Measure one way, then get the other from the length of the whole loop.

## Key insight

Every road is on exactly one of the two ways, so the two ways add up to the total. Once one way is known, a subtraction gives the other. That lets us add the way that never wraps round the end of the list.

## Questions that lead there

1. Show `question`. Which roads does the bus use going forward from the start, and which going backward?
2. How would you write both drives in code? What must each one do between the last stop and stop 0?
3. Is any road on both ways? Is any road on neither?
4. So what do the two ways add up to? If you know that and one way, how do you get the other?
5. Does the answer change if you swap the start and the destination?
6. Which of the two ways has its roads side by side in the list? Which road numbers are they?
7. Can one pass over the roads build both sums? Show `one-side`, then step through it.
8. How much time does this save over driving both ways? What does it make simpler?
9. What does it return when the two stops are the same?
10. What goes wrong if the bus only drives forward? Show `forward-only`, then step through it.
11. What goes wrong if the two stops are left out of order? Show `no-swap`, then step through it.

## Traps

- **Only driving forward.** Ask what happens when forward is the longer way. Let them run `reverse-order`.
- **Leaving the two stops out of order.** Ask which roads are at least 2 and below 1. Let them run `adjacent-backward`.
- **Adding the road that leaves the higher stop.** Ask which way that road is on. Let them run `example-1`: it returns 5, not 11.

## Prerequisites

- Adding up the numbers of an array in one pass.
- Taking the smaller of two values.
