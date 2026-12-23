## Pattern

0/1 knapsack: dynamic programming over the room in the bag, with each item used at most once.

## Key insight

For each item there are two cases: leave it out, or put it in and fill the room that is left with earlier items. Both need only the best total for a given room, not which items made it. So one row of best totals is enough, updated from the largest room down.

## Questions that lead there

1. Show `question`. What makes a set of items allowed, and what makes it good?
2. Would you take the most valuable item first? Would you take the best value for its weight first? Can you find a bag where that loses?
3. How would you find the best group with no cleverness at all? Show `groups`, then step through it.
4. How many groups are there for 500 items?
5. Compare the lower half of that table with the upper half. What is different?
6. So for the last item, what are the two cases, and how much room does each leave for the others?
7. In each case, do you need to know which earlier items were picked, or only their best total?
8. Show `table` at its start. What does one box mean? Then step through it. Before each step, ask which case will win.
9. Each row reads only the row above. Could one row do? In which order should we visit the rooms?
10. Let them guess the order, then step through `up`. Which item is already in the box that the last step reads?
11. Step through `down`. Why is every box it reads safe?

## Traps

- **Picking by value for weight.** Ask whether the best item for its weight always leaves the right room for the others. Let them run `ratio-trap`.
- **Picking by value.** Ask whether one big item can block two smaller ones. Let them run `big-prize`.
- **Visiting the rooms from small to large.** Ask who wrote the total they just read. Step through the picture that goes up, then let them run `reuse-pair`.
- **Going past the item's weight.** Ask what `room - weight` is when the room is smaller than the item. Let them run `nothing-fits`.

## Prerequisites

- Lists and nested loops, including a loop that counts down.
- Taking the larger of two numbers, and keeping a best so far.
