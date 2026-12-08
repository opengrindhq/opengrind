## Pattern

Sort the points, then count the places where the direction changes.

## Key insight

Only neighbouring steps can share a line. Two steps share a line exactly when they have the same steepness, and that can be checked with whole numbers by cross-multiplying, so no rounding can creep in.

## Questions that lead there

1. What order do the points need to be in before a line can be drawn through them?
2. When do two neighbouring steps belong to the same line?
3. How would you compare two steepnesses if you couldn't divide?
4. What does your count start at, and what does it add to?
5. What happens with only one point?

## Traps

- **Rounding the steepness.** Let them run `steepness-differs-slightly`. Ask why two different steepnesses might look the same as decimals.
- **Comparing with the opening step.** Let them run `first-slope-repeats`. Ask what the last two steps have in common.
- **Forgetting the order.** Let them run `shuffled-bends`. Ask what the steps are before the points are sorted.

## Prerequisites

- Sorting a list of pairs by one of its values.
- The idea of steepness as rise over run.
- Why products of numbers near 10^9 need more than 32 bits.
