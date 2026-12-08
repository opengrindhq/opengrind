## Pattern

Two searches from the two edges of a grid, each walking in the direction water can climb, and then the cells the searches share.

## Key insight

Water runs downhill, so asking "where can this cell's water go?" for every cell repeats a lot of work. Asking "which cells could send water to this ocean?" starts from the ocean once. Walking uphill from the edge finds the same cells in one pass.

## Questions that lead there

1. Pick one cell in the middle. How would you check whether its water reaches the top edge? How long would that take for every cell?
2. Which cells touch the Pacific? Which touch the Atlantic?
3. If water flows from A to B when B is not higher, what does that mean when you walk from the ocean?
4. Does water move between two cells of equal height?
5. How many times is each cell visited by one search from an edge?

## Traps

- **Following the lowest neighbour.** Let them run `lowest-step-trap`. Ask whether the water has only one way down.
- **Ignoring flat stretches.** Let them run `equal-step-trap`. Ask what happens when two neighbours have the same height.

## Prerequisites

- Grid traversal with a stack or queue.
- Set intersection.
- Graph reachability, in the form of a search from several starting points at once.
