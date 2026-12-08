## Reverse each row, then invert it

For each row, make a reversed copy. Then make a second copy with every value swapped, 0 for 1 and 1 for 0. Two loops over the row, each simple. Time O(n²), and O(n²) space for the new grid.

## Swap the two ends and invert

Each row can be done in one pass. Keep one pointer at the left end and one at the right end. Swap the two cells, and invert each one as it moves into the other's place. Then step both pointers inwards and repeat until they meet.

When the pointers meet on the same cell, which happens in a row with an odd number of cells, that cell is its own mirror. Treat it like any other pair: swapping it with itself and inverting leaves it inverted once. The loop must therefore keep going while the pointers are equal, not only while they are apart.

Each row is touched once, so the time is O(n²), the size of the grid. The only extra space is the copy of the output.

Walkthrough on the first row of `[[0, 1, 1], [1, 0, 0], [1, 1, 0]]`:

- Positions 0 and 2 hold 0 and 1. Swap them and invert each: position 0 gets 1 - 1 = 0, and position 2 gets 1 - 0 = 1. The row is now 0, 1, 1.
- The pointers meet on position 1, which holds 1. Its inverse is 0. The row is now 0, 0, 1.

That matches the answer for the top row. The other rows follow the same steps.
