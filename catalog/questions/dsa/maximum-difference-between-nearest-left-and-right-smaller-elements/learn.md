## Pattern

A monotonic stack: one walk from each end, keeping only the values that can still be somebody's nearest smaller one.

## Key insight

Once a value arrives, every earlier value at least as large can go for good. The new value is nearer to everything later, and no larger. What stays rises from bottom to top, so the nearest smaller value is the first one on top that is smaller.

## Questions that lead there

1. Show `question`. Which two values does position 3 find, and how far apart are they?
2. What does a side count as when nothing on it is smaller? Try position 1.
3. How would you find both values with no cleverness at all? Show `look-outwards`, then step through it.
4. Look at column 3 of the grid. Who looks at 9, and does it ever help them?
5. We walk left to right and pass 9, then reach 2. Can 9 ever be the nearest smaller value for a later position?
6. So which earlier values can go when a new one arrives? What if they are equal?
7. What order are the kept values in? Which one should we check first? Show `left-walk`, then step through it.
8. How do we get the right side? Show `right-walk`. Why must its stack start empty?
9. What is left to do with the two lists? Show `differences`.
10. One value can take many others off. Why is each walk still linear?

## Traps

- **Keeping equal values.** Ask: "Is 3 strictly smaller than 3?" Let them run `equal-pair`.
- **Taking the smallest value, not the nearest.** Ask which value to the left of 30 is the closest smaller one. Let them run `example-2`.
- **Skipping a position with a missing side.** Ask what that side counts as. Let them run `falling`.
- **Reusing the left walk's stack for the right walk.** Ask which side its values came from. Let them run `rising`.
- **Taking the difference of positions, not values.** Ask what the task subtracts. Let them run `example-2`.

## Prerequisites

- Arrays, and walking one from either end.
- A stack: push, pop, and reading the top.
