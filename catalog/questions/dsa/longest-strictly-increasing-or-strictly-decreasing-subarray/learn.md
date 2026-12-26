## Pattern

One pass that keeps the length of the steady climb and the steady drop ending at the current value.

## Key insight

The longest climb ending at a value depends only on the value before it and the climb that ended there. If this value is larger, the climb grows by 1. If not, it restarts at 1. A drop works the same way in reverse, so two lengths are all we carry along.

## Questions that lead there

1. Show `question`. Which steps rise, and which fall?
2. How would you find the longest steady stretch with no cleverness at all? Show `every-stretch`, then step through it.
3. Look along a row of the grid. Once a stretch breaks, can a longer one from the same start be steady?
4. Pick one value. Which steady stretches can end there?
5. The next value is larger. What happens to the climb that ended just before it? What happens to the drop?
6. What do you need to remember from the value before, and what can you forget? Show `grow-or-restart`, then step through it.
7. Look at the crossed-out values. Why can no later stretch use them?
8. Two neighbours are equal. What should both lengths be now? Show `equal-let-through`, then step through it.

## Traps

- **Letting equal values through.** Ask: "Is 5 strictly larger than 5?" Let them run `flat-stretch-trap`.
- **Forgetting the drops.** Ask: "What is the longest steady stretch in a list that only goes down?" Let them run `falling-run-trap`.
- **Restarting only one length.** Ask: "The list just fell. Can the old climb still go on?" Let them run `zigzag`.
- **Starting the longest at 0.** Ask: "What is the answer for a list with one value?" Let them run `single-value`.

## Prerequisites

- A single loop over a list.
- Comparing each value with the one before it.
