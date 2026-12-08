## Sweep second by second

Keep the set of cells you could be standing on at the current second. For the next second, step from each of those cells to a neighbour, and keep the neighbours that are open at that second, meaning their opening second has passed. Stop as soon as the bottom-right cell is in the set, or when the set is empty. You must move every second, so an empty set means you are stuck.

This is always right, because it simulates every second. But the answer can be about the largest value plus `2 * m * n`, and the set can cover the whole grid each second. The work is O(T · m · n) time, which is far too slow at 100,000 cells.

## Earliest second per cell, smallest second first

Track the earliest second you can stand on each cell, and always settle the cell with the smallest second next. Each step changes the second by one, so a cell can only be occupied at seconds of one fixed parity. You can waste two seconds at a time by stepping back and forth, and the step back is always onto a cell you have already stood on. So a neighbour that isn't open yet is entered at its opening second if the parity fits, and one second later if it doesn't.

There is one start-only case. If both neighbours of the top-left cell are still closed at second 1, you must step onto a closed cell, so the answer is -1.

Walk through `[[0, 4], [1, 3]]`:

- Second 0 is the start. The cell below it is open at second 1, so it is taken at second 1.
- The bottom-right cell opens at second 3, but it can only be entered at even seconds. The earliest is second 4, reached from the cell below the start.
- The cell to the right opens at second 4 and is entered at second 5, so it doesn't improve anything.

The answer is 4. Each cell is settled once, and each settle takes O(log(m · n)) heap work: O(m · n · log(m · n)) time, O(m · n) space.
