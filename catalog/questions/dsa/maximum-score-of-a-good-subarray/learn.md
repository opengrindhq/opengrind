## Pattern

Fix one position and grow a range outward from it, choosing the side that keeps the best value longest.

## Key insight

The score of a window is set by its smallest value. As the window grows, that smallest value can only fall. For each possible smallest value, the best window is the widest one around `k` that stays above it, and widening toward the larger neighbour walks through all of those windows.

## Questions that lead there

1. Write the brute force out loud. Which windows must it try, and how many are there?
2. For one window, which single value decides its score?
3. If you add a value to the window, what can happen to that smallest value?
4. Imagine you could only ever add one neighbour. Which one would you add first, and why?
5. When one side runs out, what is left to do?

## Traps

- **Always widening left first.** Ask: "What's on the right side? Does it ever get a turn?" Let them run `left-first-trap`.
- **Stopping at the first dip.** Ask whether a smaller value always ends the search. Let them run `stop-dip-trap`.
- **Forgetting the last step.** Ask whether the score after the final addition has been counted. Let them run `limit-pair`.

## Prerequisites

- Arrays with indices and ranges.
- Running minimum and maximum while scanning.
- Comparing two options by a simple local rule and why that rule is safe.
