## Pattern

Sort, then slide a window: keep the largest group that the budget can make equal as the target moves right.

## Key insight

The cheapest values to raise to a target are the ones just below it, so after sorting the best group is a window ending at the target. Its cost is `target × size − total`. A window that costs too much never fits a later target, so the left end only moves forward.

## Questions that lead there

1. Show `question`. You may only add. Which columns could end up at the height of a 5?
2. Would it ever help to aim for a height that no column has?
3. For one target, which values are the cheapest to raise? What would put them side by side?
4. How would you find the best group with no cleverness? Show `every-target`, then step through it.
5. The walk from place 3 can't afford place 0. Could the target at place 4 afford a group that reaches place 0?
6. So what can you carry from one target to the next?
7. The window holds some values that add up to `total`. If all of them became the target, what would they add up to? So how many steps is that?
8. When the cost is over the budget, which end do you drop? Show `window`, then step through it.
9. Could the left end ever need to go back?
10. What does the cost sum say if the list isn't sorted? Show `not-sorted`, then step through it.
11. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Forgetting to sort.** Ask: "Is the last value in the window always the tallest?" Let them run `unsorted-run`.
- **Stopping one short of the budget.** Ask: "Can you spend every step you are allowed?" Let them run `exact-budget`.
- **A product too big for 32 bits.** Ask: "How large can target times size get?" Let them run `half-and-half`.

## Prerequisites

- Sorting, and a pass over a list with two indices.
- Keeping a running sum as values join and leave.
