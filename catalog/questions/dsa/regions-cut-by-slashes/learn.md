## Pattern

Group touching pieces with a merge structure, then count the groups.

## Key insight

A line only cuts a cell along its diagonal, so each cell breaks into pieces that touch its neighbours along its edges. Every region is a set of pieces linked by those touches. Count the linked sets, not the cells.

## Questions that lead there

1. Can one cell hold more than one region? How many pieces does a line leave in it?
2. Look at two open cells side by side. Are they one region or two?
3. Which pieces touch across an edge that no line crosses?
4. Name each piece and list the pairs that touch. Can you group them without drawing the whole square?
5. How would you merge two groups, and how do you know how many groups are left at the end?

## Traps

- **Counting each cell on its own.** Ask: "Two open cells side by side, one region or two?" Let them run `blank-pair`.
- **Joining across the top and bottom only.** Ask: "Can a region reach its neighbour through the side?" Let them run `two-cols`.
- **Forgetting that a line is a diagonal.** Ask which two corners a slash keeps apart. Let them run `back-diagonal`.

## Prerequisites

- Grids and walking between neighbouring cells.
- Counting connected groups with a search or with a set of groups.
