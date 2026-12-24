## Pattern

Binary search for an edge, not for a value. In a sorted list, a yes-or-no question whose answer changes once can be settled by halving.

## Key insight

Found or missing, the answer is the first value that is not smaller than the target. Along a sorted list, "is it smaller?" goes from yes to no once. So one look at the middle settles a whole side.

## Questions that lead there

1. Show `question`. The target isn't in the list. Where would it go, and which values would have to move?
2. If the target were in the list, what would be true of every value before it? Can one rule cover both cases?
3. What would you do with no cleverness at all? Show `scan`, then step through it. How many answers does one look rule out?
4. Show `one-change` with the list only. Say "smaller" or "not smaller" for each value. How many times does your answer change?
5. Show the two colours, then the first blue. If I tell you one cell is orange, what else do you know? And if it is blue?
6. So which cell should we look at first? Show `halve`, then step through it.
7. The middle is blue. Can we cross out its own index too? And when it is orange?
8. What should the search do when the middle is the target itself? Show `found`, then step through it.
9. What if every value is smaller? Show `past-end`, then step through it. Why does hi start one past the end?

## Traps

- **Starting hi at the last index.** Ask: "Where does the target go when it is bigger than every value? Can your search ever return that?" Let them run `past-the-end`.
- **Returning -1 for a missing target.** Ask what the question wants when the target is not in the list. Let them run `fits-between`.
- **Moving hi past the middle.** Ask: "The middle is not smaller than the target. Could it be the very first one?" Let them trace `example-2`.
- **Moving lo only to the middle.** Ask what happens when lo and hi are next to each other and the middle is smaller. The range stops shrinking, and the loop never ends. Let them trace `example-4`.

## Prerequisites

- Sorted lists, and what the order promises.
- Integer division, for a middle that is rounded down.
- A loop that ends when two positions meet.
