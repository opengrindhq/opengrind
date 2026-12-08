## Pattern

Work from the smallest values upward, and carry the longest length from each cell to the cells above it.

## Key insight

Every step goes to a larger value, so the cells form no loops. A cell's longest path is final once all its smaller neighbours are final. So process cells in order of value, and each cell can be read the moment it is ready.

## Questions that lead there

1. Which cells can only be the end of a path, with nothing larger next to them?
2. If you knew the longest path ending at each cell, how would the next cell's answer follow?
3. When is a cell's answer final, and why?
4. What is the simplest order in which every cell is final before it is used?
5. What does the number of cells in a path have to do with the number of steps?

## Traps

- **Moving only right and down.** A longest path may need to start by going up or left. Let them run `trap-right-down`.
- **Always taking the smallest step up.** The smallest step can lead into a dead end. Let them run `trap-greedy`.
- **Equal neighbours.** Two equal values are not a step up. Let them run `plateau`.

## Prerequisites

- Walking a grid in four directions, with bounds checks.
- A queue, and the idea of processing items only once their prerequisites are done.
