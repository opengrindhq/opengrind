## Pattern

Grid connected components with a filter: first decide which cells may be used, then find the largest group of usable cells joined by sides.

## Key insight

Whether a water cell may join the new island depends only on its own eight neighbours, never on which other cells the island takes. So mark every cell that touches land, by side or corner, as blocked in one pass. What is left is fixed, and the new island can be any shape made of it, so the answer is the largest side-joined group of what is left. Each cell is marked and walked a constant number of times, so the whole thing is linear.

## Questions that lead there

1. In the first example, which water cells can't be part of the new island, and why?
2. Does a cell's right to be used change depending on which other cells you pick?
3. So can you decide, for every cell, whether it is usable before you build any island?
4. The new island may be any shape. Once you know the usable cells, what exactly are you looking for among them?
5. If you start a walk from every usable cell, how much work do you repeat?
6. A group of usable cells can wind through tens of thousands of cells. What happens to a recursive walk on it, and how do you avoid that?

## Traps

- **Only the four side neighbours.** The candidate blocks water that shares a side with land and forgets the corners. Ask: "Does the middle cell touch the land in the corner?" Run `corner-touch`.
- **Joining groups at a corner.** The candidate walks to diagonal neighbours too, so two usable groups that meet only at a corner become one island. Ask: "Are these two cells joined up, down, left or right?" Run `diagonal-gap`.
- **Adding up every free group.** The candidate counts all usable water, or sums the groups. Ask: "Can the new island sit on both sides of that land?" Run `two-pockets`.
- **Marking land into the grid while scanning it.** The candidate writes the marks back as land, so each new mark blocks its own neighbours and the blocking spreads across the row. Ask: "When the scan reaches a cell you just marked, what does it think that cell is?" Run `one-row`.
- **Deep recursion.** A recursive walk runs out of stack on a long winding path. Ask what the deepest call chain could be. Run `corridor-max`.

## Prerequisites

- Walking a grid with up, down, left and right moves, and checking bounds.
- Finding connected groups with a stack or a queue and a visited mark.
- The difference between side neighbours and all eight neighbours.
