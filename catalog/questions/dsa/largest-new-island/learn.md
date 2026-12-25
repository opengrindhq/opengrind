## Pattern

Connected components on a grid, with a filter first: find which cells may be used, then walk each group of them once and keep the largest.

## Key insight

A water cell is free when none of the eight cells around it is land. The land never changes, so the free cells are settled before any island is chosen. The new island can be any shape made of them, so the answer is the largest group of free cells joined by sides.

## Questions that lead there

1. Show `question`. Which water cells can't be part of the new island, and why?
2. If you pick one cell for the island, does that change which other cells may be used? What does that depend on?
3. Call the cells with no land around them free. What is the biggest island you can make from free cells joined by sides? Show `groups`, then step through it.
4. Can the new island use both sides of the land? What do you do with the two sizes?
5. How could you measure one group? If you start a walk from every free cell in it, what does the second walk tell you that the first one didn't?
6. What would that cost on a big stretch of open water?
7. Instead of looking around every cell, could each land cell say which cells it rules out? How many cells does it write at most?
8. How do you make sure a group is walked only once? Show `scan`, then step through it. At each cell, ask whether a walk starts there, and why.
9. How does one walk find every cell of its group? Show `one-walk`, then step through it. Before each step, ask which cell goes on the stack.
10. What if you rule out only the four cells beside land? Show `corner-missed`, then step through it. Ask which cell should not be there.
11. How much work does each cell cause, and how much space do the table and the stack need?

## Traps

- **Forgetting the corners.** Only the four cells beside land are ruled out. Ask: "Does the middle cell touch the land in the corner?" Let them run `corner-touch`.
- **Joining groups at a corner.** The walk steps diagonally too, so two groups that meet at a corner become one. Ask: "Do these two cells share a side?" Let them run `diagonal-gap`.
- **Adding up every group.** Ask: "Can the new island sit on both sides of that land?" Let them run `two-pockets`.
- **Writing ruled-out cells into the grid as land.** The loop over land cells then takes them for land, and they rule out their own neighbours. Ask: "When the loop reaches a cell you just changed, what does it think that cell is?" Let them run `one-row`.
- **Deep recursion.** A recursive walk runs out of call stack on a long winding path. Ask: "How deep could the calls go?" Let them run `corridor-max`.

## Prerequisites

- Moving up, down, left and right in a grid, and checking that a cell is inside it.
- Finding a connected group with a stack or a queue.
- The four cells that share a side with a cell, and the eight cells around it.
