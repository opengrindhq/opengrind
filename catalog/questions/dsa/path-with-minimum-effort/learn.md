## Pattern

Binary search on the answer. Guess a limit, then flood the grid to check whether a route stays within it.

## Key insight

For one limit, the question is yes or no: can you reach the corner using only steps of that size or less? A bigger limit allows all the same steps, so once the answer is yes it stays yes. One flood settles every limit on one side of it.

## Questions that lead there

1. Show `question`. What is this route's effort, and which step decides it?
2. Can you find a route in this grid with a smaller effort? Is its total smaller too?
3. Suppose I give you a limit of 3 for every step. How would you find out whether any route fits?
4. Show `flood`, then step through limit 3. Why does it go up to the 7 and not straight to the corner?
5. Step through limits 1 and 2. How do you know, when the flood stops, that no route works?
6. If a limit works, what can you say about a bigger one? If it fails, what about a smaller one?
7. What are the smallest and the largest answers possible?
8. Which limit would you try first? Show `halve-limits`, then step through it. Ask what each try crosses out before showing it.
9. When a limit works, why does it stay in the range?

## Traps

- **Moving only right or down.** Ask: "Can the best route go back up?" Let them run `detour-up`.
- **Comparing strictly.** Ask: "Is a step exactly equal to the limit allowed?" Let them run `flat-bump`.
- **Adding up the steps.** Ask for the total and the effort of both routes in `example-4`. The smaller total has the larger effort.

## Prerequisites

- Grids and neighbouring cells.
- A breadth-first search that visits each cell once.
- Binary search over a range of integers.
