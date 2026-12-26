## Pattern

0-1 BFS: the cheapest route when every step costs 0 or 1, using a double-ended queue.

## Key insight

Take the cheapest waiting cell, at cost d. A neighbour reached sideways also costs d, so it joins the front. A neighbour above or below costs d + 1, so it joins the back. The line stays in order of cost with no sorting, and the first cost a cell gets is its final one.

## Questions that lead there

1. Show `question`. Which steps change the cost, and which are free?
2. Show `count-every-step`, then step through it. Why is the count wrong?
3. Give each cell a cost: the least cost found to reach it. Among the cells still waiting, which cost can you trust? Why?
4. Show `cheapest-first`, then step through it. Row 2, column 0 waits while three other cells go first. Which are they, and why?
5. The heap can sort any costs. Which costs can a single step add here?
6. The cheapest waiting cell costs d. What does the cell beside it cost? And the cells above and below?
7. So where in a line can each of them join, with no sorting? Show `two-ends`, then step through it.
8. What would go wrong if free steps joined the back?
9. Can a cell in that line get a cheaper cost later? Think about whether the costs in one row are even or odd.

## Traps

- **Counting every step.** Ask: "Does a sideways step add to the cost?" Let them run `straight-row`.
- **Swapping the costs.** Ask: "Which direction does the statement charge for?" Let them run `column-run`.
- **Forgetting to check the start.** Ask: "What if the start is blocked?" Let them run `start-blocked`.
- **Only going right and down.** Ask: "What if the way through leads back up?" Let them run `detour-up`.

## Prerequisites

- Breadth-first search on a grid.
- A min-heap, which hands back its smallest item.
- A double-ended queue: adding and removing at both ends takes constant time.
