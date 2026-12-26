## Pattern

Prefix sums on a sorted list: split it at each position, and turn each side into a count and a sum.

## Key insight

No value before a position is larger than its value `x`, and no value after it is smaller. So every difference has a known sign. The left side is its count times `x`, minus its sum. The right side is its sum, minus its count times `x`.

## Questions that lead there

1. Show `question`. What does the first box of the result add up?
2. How would you get every answer with no cleverness? Show `every-gap`, then step through it.
3. How many distances is that for 100,000 values?
4. Look at the picture at `x = 4`. Which rows stop short of `x`, and which run past it? Why are they never mixed?
5. Take the rows above `x`. If each one were `x` squares wide, how many squares is that? Which of them are not distance?
6. Now the rows below `x`. You know their sum. What do you take away?
7. Show `two-blocks`, then step through it. Before each step, ask for the blue count and the orange count.
8. When we move to the next `x`, what changes in the sum above? How do we get the sum below without adding it up?
9. What if the next value equals `x`?

## Traps

- **Letting the two sides cancel.** One absolute value around the whole sum hides distance. Ask what a value on each side of x does to it. Let them run `signed-sum-trap`.
- **Dropping repeated values.** Ask how many rows two equal values fill. Let them run `dedupe-trap`.
- **Adding x to the left sum too early.** Ask which values the left sum should hold when x is measured. Let them run `two-values`.
- **Counting x among the values after it.** Ask how many positions come after the last one. Let them run `two-values`.

## Prerequisites

- Arrays and a single pass from left to right.
- Absolute difference as the distance between two numbers.
