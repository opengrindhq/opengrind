## Pattern

For every cell of a grid, measure how far something extends in each direction, then combine the four measures into one answer.

## Key insight

The arms of a plus sign are limited by the closest blocker in each direction. For a cell, the count of ones running into each direction is one more than its neighbour's count, so four passes give every cell its arm lengths. The plus sign at a cell is as big as its shortest arm allows.

## Questions that lead there

1. For one cell, which of its four arms decides how big the plus sign can be?
2. Going up from a cell, how does its count relate to the count of the cell just above it?
3. Does the centre cell count as part of each arm, or is it separate? What does a lone one give?
4. Why do the up and left counts need one pass from the top left, and down and right need one from the bottom right?
5. Can you find the best cell without storing all four tables, and what would you need to keep?

## Traps

- **Ignoring one arm.** Ask: "Which arm could a mine block, and does your check look at all four?" Let them run `right-arm-trap`.
- **Letting a mine be the centre.** Ask: "Does the centre need to hold a one?" Let them run `centre-mine-trap`.

## Prerequisites

- Two-dimensional arrays, and filling them in a chosen order.
- Taking the smallest of a few values, and the largest over a grid.
