## Pattern

Count the connected pieces of a grid, then ask how few removals break that count. A grid problem where you test changes one at a time.

## Key insight

Only one fact about the answer matters: it is never more than two days. So after checking the cases of zero and one day, two days always finish the job.

## Questions that lead there

1. How do you count the islands in a grid? What does a count of zero or two mean for the answer?
2. Suppose the grid has one island. What is the fewest days you could need?
3. If one turned cell splits the island, which cells would those be? What do they have in common?
4. Can a grid that is only a closed ring of land be split by one turn? Why not?
5. Is there any grid that needs more than two days? Try a few shapes by hand.
6. So how many checks do you really need, and in which order?

## Traps

- **Forgetting the zero-island case.** Ask: "Is a grid with no land connected?" Let them run `single-water-cell` and `all-water`.
- **Assuming one cut is always possible.** Let them run `ring-3x3`, where no single cell splits the loop.
- **Missing a one-day cut on a line.** Let them run `line-of-three`.
- **Counting leaving no land as no split.** Let them run `lone-cell`.

## Prerequisites

- Flood fill (breadth-first or depth-first search) on a grid.
- Counting connected components.
- Copying a grid before changing it.
