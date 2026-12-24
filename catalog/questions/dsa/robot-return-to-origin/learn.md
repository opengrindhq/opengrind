## Pattern

Simulation that keeps only the position: one running total for each axis, and no path.

## Key insight

The two totals, ups minus downs and rights minus lefts, are the robot's position. Opposite steps take each other back whatever comes between them, so the order doesn't matter. The robot is home exactly when both totals are 0.

## Questions that lead there

1. Show `question`. After the first move, how would you say where the robot is?
2. Does the answer need the path, or only the place where it ends?
3. How many numbers does a place on the grid take?
4. Which of those numbers does `U` change? Does it touch the other one?
5. Show `round-trip`, then step through it up to the `D`. What did the `D` take back? Did the `R` in between matter?
6. Finish the steps. What must be true of the two totals for the robot to be home?
7. If you shuffled the letters, which would change: the path, or the end?
8. Show `left-over`, then step through it. One total is back to 0. Is the robot home?

## Traps

- **Checking only the ups and downs.** Ask where the robot is sideways at the end. Let them run `sideways-leftover`.
- **One total for all four letters.** Ask whether a step left can take back a step up. Let them run `mixed-axes`.
- **Returning true the first time both totals are 0.** Ask whether any moves are left. Let them run `zigzag-diag`.
- **Asking the walk to retrace itself.** Ask whether the robot must come back the way it went. Let them run `square-loop`.

## Prerequisites

- Reading a string one letter at a time.
- Keeping a running total and checking it after the loop.
