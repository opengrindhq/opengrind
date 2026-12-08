## Pattern

A question about the shape of a set of values, asked of many ranges. Put the values in a standard order, then compare neighbours.

## Key insight

Ignore the original order. Once a range's values are in order, a progression is exactly a run where every neighbouring gap is the same. One pass with the first gap settles it.

## Questions that lead there

1. Does the order the values appear in change whether they can form a progression?
2. If the values were lined up, what would every neighbouring gap have to equal?
3. Is it enough to look at the smallest and largest values and see that the span divides evenly?
4. What is the cheapest way to get a range's values into a fixed order?
5. How many values can a range hold here, and how many queries are there?

## Traps

- **Checking in the given order.** Ask whether the answer changes if the values are reshuffled. Let them run `order-trap`.
- **Checking that values fit a grid, not that they fill it.** Ask whether every grid point has a value, and whether any value repeats. Let them run `grid-repeat-trap`.
- **Sorting the original array.** Ask what the next query sees after the first sort. Let them run `overlap-after-sort`.
- **Forgetting two values always pass.** Ask what a range of two values looks like. Let them run `two-values`.

## Prerequisites

- Sorting a list, and what a sort costs.
- Ranges over an array, with inclusive ends.
