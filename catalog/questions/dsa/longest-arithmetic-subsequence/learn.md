## Pattern

Work through the positions from left to right, and let each position remember its best runs by step.

## Key insight

A run is only ever extended at its last number, so the step of a run is known the moment it reaches a position. For each position and step, only the longest run ending there matters, because every extension that works for a shorter run with that step works for the longer one too.

## Questions that lead there

1. How many runs have a fixed first pair? What does trying them all cost for 1000 numbers?
2. For a run that ends at a position, what do you need to know to add one more number to it?
3. Two runs end at the same position with the same step. Which one should you keep?
4. Can you store that answer once per position and step, instead of once per run?
5. When you reach a new position, which earlier positions can you extend, and by what step?

## Traps

- **Neighbours only.** Ask whether a run has to use adjacent numbers. Let them run `skip-one-between`.
- **Fixed first step.** Ask what happens if the first two numbers are not in the best run. Let them run `early-gap-trap`.
- **Repeated values.** Ask what step equal values have. Let them run `repeats-mixed`.
- **Equal values everywhere.** Let them run `all-equal-run` and check that a step of zero is allowed.

## Prerequisites

- Nested loops over positions, and a dictionary keyed by a number.
- Why storing one best value per position and step is enough, at least informally.
