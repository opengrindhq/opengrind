## Pattern

Scan once from one end, carrying the best value seen so far.

## Key insight

An element is a leader only if it beats everything to its right. If you walk from the right, the thing you need to know is one number, the largest value so far. That number is enough to decide each element.

## Questions that lead there

1. For one element, what must be true of everything to its right?
2. How many comparisons does checking every element to the right take?
3. Does the element directly to the right tell you enough?
4. Which direction lets you carry one number along, instead of rechecking the right side?
5. Why must a tie with a value on the right not count?

## Traps

- **Only checking the neighbour.** Ask: "What if a bigger value sits two places to the right?" Let them run `neighbour-trap`.
- **Counting ties.** Ask: "The statement says strictly greater. What does that do to the first of two equal values?" Let them run `ties-trap`.

## Prerequisites

- Walking an array from either end.
- Keeping a running maximum.
- Reversing a list.
