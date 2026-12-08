## Pattern

Nested groups where each wrap multiplies what is inside, so the score depends on depth.

## Key insight

Each wrap doubles everything inside it. A bare pair under d wraps is worth two to the power of d, so the depth of each pair is all that is needed.

## Questions that lead there

- What is one bare pair worth, and what does one more wrap do to it?
- As you read left to right, what number tells you how many wraps a pair sits under?

## Traps

- Scoring every closing bracket, not only the one that ends a bare pair: `wrapped-pair`.
- Getting the power off by one when the depth is read at the wrong moment: `triple-wrap`.

## Prerequisites

Balanced brackets read with a depth counter, and powers of two.
