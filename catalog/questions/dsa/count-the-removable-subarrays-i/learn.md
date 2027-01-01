## Pattern

Scan once from each end, so that testing a removal takes one comparison instead of a walk through the list.

## Key insight

A removal leaves a left piece and a right piece. Each must rise on its own, which the two scans settle for every removal at once. Then only the two values where the pieces meet are left to compare.

## Questions that lead there

1. Show `question`. Take out 5, 4 and 1. What is left, and does it always go up?
2. How would you count the removals that work with no cleverness at all? Show `every-removal`, then step through it.
3. Look at the last three rows of the grid. Why does every removal there fail?
4. So what must be true of the piece that stays on the left? And of the piece on the right?
5. How far does this list go up from the left before it breaks? And from the right? Show `rising-ends`, then step through it until both ends are found.
6. Which rows and columns can you cross out now, without testing anything?
7. In a blank cell, both pieces go up. What could still be wrong?
8. When is there no join to check at all? Step through the rest of `rising-ends`.
9. What does each test cost now, and what did it cost before?

## Traps

- **Forgetting the join.** Ask: "You took out the 1 from 3, 1, 2. Which two values sit side by side now?" Let them run `join-trap`.
- **Comparing at a join that isn't there.** A removal that reaches an end leaves at most one piece. Let them run `single-value` and `falling`, and ask what the code reads on each side.
- **Stopping the first index one short.** The removal may start right after the rising left end. Let them run `join-trap`.
- **Letting equal values pass.** Strictly increasing means bigger, not "at least as big". Let them run `equal-run`.

## Prerequisites

- Arrays and index arithmetic.
- Going over every subarray with two nested loops.
