## Pattern

A longest path over steps that never loop: finish each cell only after every cell that leads into it (a topological sort).

## Key insight

Every step goes to a larger number, so steps never form a loop. A cell's longest path is final once all its smaller neighbours are final.

## Questions that lead there

1. Show `question`. What makes a step allowed? Can a path step between two equal numbers?
2. How would you find the longest path with no cleverness at all? Show `every-path`, then step through it.
3. What do the orange boxes have in common? What was wasted?
4. Look at paths that end at a cell instead. Where can such a path arrive from?
5. Show `arrows` up to the allowed steps. Can following arrows ever bring you back to the same cell?
6. Which cells are final straight away? Now show the cells with no arrow in.
7. Why can't we settle the 5 as soon as the first path reaches it? Show the cell that must wait.
8. So when may a cell be used, and how would you keep track of that? Show `peel`, then step through it.
9. How often is each cell taken now?

## Traps

- **Moving only right and down.** A longest path may need to go up or left. Let them run `trap-right-down`.
- **Always taking the smallest step up.** It can lead into a dead end. Let them run `trap-greedy`.
- **Letting a cell join after its first offer.** A better offer may still come. Ask what the 5 would hold in `example-4`.
- **Stepping between equal numbers.** Equal is not larger. Let them run `plateau`.

## Prerequisites

- Walking a grid in four directions, with bounds checks.
- A queue: items join at the back and leave from the front.
