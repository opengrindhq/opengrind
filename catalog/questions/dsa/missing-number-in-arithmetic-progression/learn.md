## Pattern

Binary search over positions, for the first value that is ahead of the value expected there.

## Key insight

The two ends give the step, so we know what every position should hold: `first + i × step`. Before the gap every value matches. After it, every value is exactly one step ahead. So one comparison at the middle rules out about half of the positions, and the missing value is the one expected at the first position that is ahead.

## Questions that lead there

1. Show `question`. If the missing value were put back, how many values would there be?
2. How big is one step, then? Which two values can you trust for that? Show `find-step`, one stage at a time.
3. So what should position `i` hold?
4. How would you find the missing value with no cleverness at all? Show `walk`, then step through it.
5. Where would the gap have to be for that walk to be slow?
6. Look at a value after the gap. How far is it from its expected value, and why? Show `one-split`.
7. Can the values go back to matching after that?
8. You compare the middle value and it matches. What can you rule out?
9. And if it is ahead? Why must you keep the middle itself? Show `halve`, then step through it.
10. `lo` and `hi` have met. What do you return, and why is it not the value stored there?

## Traps

- **Reading the step from the first two values.** Ask: "What if the gap lies between those two?" Let them run `missing-second`.
- **Dividing by one less than the count of values.** Ask: "How many steps lead from the first place to the last, once the missing value is back?" Let them run `divisor-trap`.
- **Dropping the middle when it is ahead.** Ask: "Could the middle be the first one ahead?" Let them run `example-4`.
- **Returning the value stored where the search ends.** That value comes after the gap. Ask: "Is the missing value in the list?" Let them run `example-1`.

## Prerequisites

- Binary search on a sorted array.
- Evenly spaced values: each one is the first plus a number of equal steps.
