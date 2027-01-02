## Pattern

0-1 BFS: the cheapest walk when every step costs 0 or 1, using a double-ended queue.

## Key insight

Always spread from the waiting cell with the least damage, d. A safe neighbour also has damage d, so it joins the front. An unsafe one has d + 1, so it joins the back. The line stays in order with no sorting, and the first number a cell gets is its final one.

## Questions that lead there

1. Show `question`. How much health does this walk lose, and where? Is the health left enough?
2. Would you rather have the walk with the fewest steps, or the one with the fewest unsafe cells?
3. Give each cell its damage: the least health lost to stand on it. If you knew it for every neighbour, how would you work out the cell between them?
4. Show `sweeps`, then step through it. Why was the bottom-left cell's first number too high?
5. How much of the last two sweeps was needed?
6. Which cell's number could we trust at once, without coming back to it?
7. Suppose we take cells from a plain queue. Show `plain-queue`, then step through it. Which cell is taken too early?
8. The waiting cell with the least damage has d. What does a safe neighbour get? And an unsafe one?
9. So where in the line can each of them join? Show `safe-first`, then step through it.
10. Once you have the last cell's damage, how do you compare it with the health?

## Traps

- **Fixing a number when a plain queue first reaches a cell.** Ask: "Is the first walk to arrive always the one that loses least?" Let them run `needs-to-climb`.
- **Only going right and down.** Ask: "What if the safe cells lead back up?" Let them run `needs-to-climb`.
- **Accepting a walk that leaves 0 health.** Ask: "How much health is left at the end, and is that enough?" Let them run `tie-trap`.
- **Forgetting the start cell's own cost.** Ask: "What is your health before the first step?" Let them run `unsafe-start`.
- **Stopping after one sweep.** Ask: "Which cells were read before their best neighbour had its number?" Let them run `needs-to-climb`.

## Prerequisites

- Breadth-first search with a queue.
- Reading a grid as cells with up to four neighbours.
- A double-ended queue: adding and removing at both ends takes constant time.
