## Pattern

Counting arrangements one column at a time, where each new column can only be finished in a few fixed ways.

## Key insight

A cover of a board n columns wide ends in one of a few shapes. Each shape leaves a smaller board behind, so the count at width n is built from counts at smaller widths. The stepped edges are the subtle part: a single L-tromino can close them, but the pieces that create them take up more than one column.

## Questions that lead there

1. How can the rightmost column of a cover be finished?
2. Which of those endings leave a flat edge, and which leave a stepped one?
3. How many columns does each ending take up?
4. Does the count at width n depend only on a few smaller widths?
5. What is the smallest set of starting values you need?

## Traps

- **Dominoes only.** Ask: "On a board three columns wide, can you cover the corner with a tile that isn't a domino?" Let them run `three-columns`.
- **Mixing up the step width.** Ask how many columns the two trominoes of a closed step take together. Let them run `five-columns`.
- **Overflow.** Ask what a 32-bit integer does with a sum near two billion. Let them run `wrap-trap`.

## Prerequisites

- Counting by recurrence over a length.
- Taking a remainder after each step to keep numbers small.
- Checking small cases by hand before trusting a formula.
