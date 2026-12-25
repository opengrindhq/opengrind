## Pattern

0-1 BFS: the cheapest route when every step costs 0 or 1, using a double-ended queue.

## Key insight

Take the cheapest waiting cell, at cost d. An open neighbour also costs d, so it joins the front. A wall costs d + 1, so it joins the back. The line stays in order of cost with no sorting, and the first cost a cell gets is its final one.

## Questions that lead there

1. Show `question`. What does a step onto open ground cost? And a step onto a wall?
2. Does the route with the fewest steps always cross the fewest walls?
3. Give each cell a cost: the fewest walls knocked down to stand on it. Among the unfinished cells, which cost can you trust? Why?
4. Show `scan`, then step through it. How many cells does each step read to finish one?
5. How many reads is that for 100,000 cells?
6. Suppose we take cells from a plain queue instead. Show `plain-queue`, then step through it. Which cell comes off too early?
7. The cheapest waiting cell costs d. What does an open neighbour cost? And a wall?
8. So where in the line can each of them join, with no sorting? Show `open-first`, then step through it.
9. Can a cell in that line ever get a cheaper cost later? Think about what every way into it adds.

## Traps

- **Counting steps, not walls.** Ask: "Does the shortest route always cross the fewest walls?" Let them run `zigzag-corridor`.
- **Fixing a cost when a plain queue first reaches a cell.** Ask: "Was the cell at the front the cheapest one waiting?" Let them run `first-visit-trap`.
- **Only going right and down.** Ask: "What if the open ground leads back to the left?" Let them run `zigzag-corridor`.
- **Scanning every cell to find the cheapest.** It gives the right answers, but too slowly. Let them run `large-single-row`.

## Prerequisites

- Breadth-first search with a queue.
- Reading a grid as cells with up to four neighbours.
- A double-ended queue: adding and removing at both ends takes constant time.
