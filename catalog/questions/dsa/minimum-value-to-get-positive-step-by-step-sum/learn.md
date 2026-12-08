## Pattern

Find the lowest point a running total reaches, then shift the start so that point is one.

## Key insight

Every running total is the start plus the sum of the numbers so far. The start only has to be big enough to lift the lowest of those sums up to one. So one pass that tracks the lowest sum gives the answer, and the answer is never less than one because the start must be positive.

## Questions that lead there

1. What does the running total look like after each step, if the start is a fixed number?
2. Which running total is the hardest to keep above one?
3. If the lowest running total is minus three, what must the start be at least?
4. What if the list never dips below zero at all? What is the smallest start then?
5. Do you need to try every start, or can one pass tell you the lowest total?

## Traps

- **Forgetting the floor of one.** A list that only goes up still needs a start of one, not zero. Let them run `floor-trap`.
- **Looking at single numbers.** The smallest number in the list is not the lowest running total. Let them run `min-element-trap`.
- **Forgetting to start the lowest value at zero.** Without it, a list whose totals all stay positive gives a start below one. Let them run `rising`.

## Prerequisites

- Running totals of a list.
- Keeping a minimum while walking through a list.
