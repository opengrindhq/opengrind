## Pattern

Scan a grid once. At each piece of land not yet marked, count one island and mark everything joined to it.

## Key insight

Every island has one cell that the scan reaches first. Counting there, and marking the whole island at once, means no island is counted twice.

## Questions that lead there

1. Which cells around a land cell belong to its island? Put up `question`, then `diagonal` once they have answered.
2. Could you count an island by looking only above and left of each cell? Try it on a U shape before answering. Then put up `shortcut` and step through it.
3. When the scan finds land, what would you need to know to say it is a new island?
4. What could you do to an island's cells so the scan never counts them again? Put up `scan` and step through it. Ask why unmarked land must be a new island.
5. From one cell, how do you reach the rest of its island without missing any? Put up `spread` and step through it. Before each step, ask which cells will join.
6. Should a cell be marked when it goes on the stack, or when it comes off?
7. How much work does each cell cause, and how much can the stack and the marks hold?

## Traps

- **Counting corner touches.** Ask: "Does touching at a corner join two cells?" Let them run `diagonal-trap`.
- **Counting by the cells above and left.** Ask: "Can one island have two such cells?" Let them run `u-shape`.
- **Forgetting to mark cells.** Ask: "What happens when the flood steps back to the cell it came from?" Let them run `all-land-small`.

## Prerequisites

- Walking a grid with two nested loops, and checking that a cell is inside the grid.
- Keeping a stack or a queue of things still to visit.
