## Pattern

Running totals with a lookup: turn "a run that adds up to the target" into "two running totals that differ by the target".

## Key insight

The sum of a run is the running total at its end minus the running total just before its start. So at each end, you only need to know whether an earlier running total equals the current one minus the target. A map of first positions answers that in one step.

## Questions that lead there

1. How many runs does a 100,000-value array have, and how long would adding up each one take?
2. If you know the running total at every position, how do you get the sum of a run from one position to another?
3. For a fixed end, what earlier total would make the run add up to the target?
4. Which structure finds an earlier value in one step? What must it store?
5. The values can be negative. Which of your ideas still works when a run can overshoot and come back down?
6. What happens when the target is zero?

## Traps

- **Shrinking a window when the sum is too big.** Ask: "If you drop the left value, does the sum always go down?" Let them run `negatives-overshoot`.
- **Storing the current total before looking it up.** Ask: "With a target of zero, what does the lookup find?" Let them run `zero-target-no-match`.

## Prerequisites

- Arrays and running totals.
- Maps: store a value, look it up by key.
