## Pattern

Flood fill to count islands, inside a loop that tries one change at a time. A limit on the answer keeps the loop short.

## Key insight

Two days always do it. The first land cell in reading order has land only to its right and below, so turning those two cells to water cuts it off. That leaves only zero days and one day to test.

## Questions that lead there

1. Show `question`. How many islands are there now, and which counts mean disconnected? Is zero one of them?
2. How would you count the islands in a grid?
3. With no cleverness at all, how would you find the fewest days? Show `try-sets`, then step through it.
4. Nothing there says when to stop. Could a large island need five days, or ten?
5. Read a grid row by row and stop at the first land cell. Show `cut-off` up to the first land cell. Which of its four sides can be land, and why not the others?
6. How many days would it take to cut that cell off from the rest? Now show its neighbours turned to water.
7. What if the island has only one, two or three cells? Work through each.
8. So which numbers of days are left to test? Show `one-flip`, then step through it.
9. What do you return if no single cell works, and why is there no need to try a pair?

## Traps

- **Forgetting that zero islands is disconnected.** Ask: "Is a grid with no land connected?" Let them run `all-water`.
- **Waiting for two or more islands after a turn.** Turning the only land cell leaves none. Let them run `lone-cell`.
- **Assuming one day is always enough.** Ask which cell would split a ring. Let them run `ring-3x3`.
- **Assuming a connected grid always needs two days.** Let them run `line-of-three`.
- **Not putting the cell back before the next try.** The turns pile up, so a later count is for several days. Let them run `example-3`.
- **Joining cells that touch at a corner.** Let them run `diagonal-pair`.

## Prerequisites

- Flood fill (breadth-first or depth-first search) on a grid.
- Counting connected components, the separate groups of joined cells.
- Copying a grid before changing it.
