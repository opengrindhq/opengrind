## Pattern

Search over a cap on one painter's total. The time per unit is only a multiplier, applied at the end.

## Key insight

Each painter takes a run of neighbouring boards, so a cap on the total can be checked greedily in one pass: fill the current painter until the next board would go over the cap, then start a new painter. A cap that works also works for any larger cap. So the yes and no answers split cleanly, and a search finds the smallest yes. Multiply by the time per unit last, and take the modulus after that.

## Questions that lead there

1. What decides how long the job takes?
2. For a fixed cap, how do you hand out the boards in order?
3. If one cap works, does a bigger cap work too?
4. Does the best cap depend on the time per unit?
5. What is the smallest cap you need to consider, and the largest?

## Traps

- **Equal counts of boards.** Ask: "If one board is very long, does an equal count per painter still make sense?" Let them run `uneven-boards-trap`.
- **Forgetting the time per unit.** Ask: "What unit is the answer measured in?" Let them run `unit-time-trap`.
- **Overflow.** The product of the cap and the time per unit can be larger than a 32-bit integer. Let them run `big-product`.

## Prerequisites

- Walking a list with a running total.
- Searching a range of numbers for the smallest value that passes a yes or no check.
