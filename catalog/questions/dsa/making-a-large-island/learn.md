## Pattern

A grid of connected regions. Measure each region once, then combine the regions around each empty cell.

## Key insight

Flipping one zero only changes the islands that touch it. Every other island keeps its size. So the work splits in two: find each island's size once, and for each zero add up the islands on its four sides, counting each island once.

## Questions that lead there

1. If you flip one zero, which islands change, and by how much?
2. How many times would you flood-fill if you measured every flip from scratch?
3. Could you measure each island once and remember its size?
4. For one zero, how many of its four sides can belong to the same island?
5. So what must you do with the sides before you add their sizes?
6. What happens when the grid has no zeros?

## Traps

- **Counting one island twice.** Ask: "If one island touches the zero on two sides, how often should its size count?" Let them run `same-island-twice`.
- **Looking one way only.** Ask: "Which neighbours of a zero did you check?" Let them run `forward-only`.
- **Adding one to the biggest island.** Ask: "What does flipping a zero between two islands do to both?" Let them run `bridge-two`.

## Prerequisites

- Flood fill over a grid, from one cell to all cells it connects to.
- Using a set to count each item once.
