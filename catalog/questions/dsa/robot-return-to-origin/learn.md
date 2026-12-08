## Pattern

Net movement: the final position depends on how far the walk went in each direction, not on the order of the steps.

## Key insight

Each opposite pair of moves cancels. Up cancels down, and right cancels left. So the robot is home exactly when each pair has equal counts, and the order of the letters is irrelevant.

## Questions that lead there

1. What does the position look like after the first move?
2. Does the order of the moves change the final position?
3. What does one step up and one step down do together?
4. Do the two axes depend on each other?
5. How many numbers do you need to keep while you read the moves?

## Traps

- **Checking only one axis.** Ask where the robot is sideways at the end. Let them run `sideways-leftover`.
- **One total for all four letters.** Ask whether a step up can cancel a step left. Let them run `mixed-axes`.
- **Requiring the walk to retrace itself.** Ask whether the robot must come back along the path it left on. Let them run `square-loop`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a running total and checking it at the end.
