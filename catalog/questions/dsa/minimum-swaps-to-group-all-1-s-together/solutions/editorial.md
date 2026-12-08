## Recount every placement

The block of 1s has one position for every 1 in the row, so call that count `t`. The block can start at any place where `t` positions fit. For each start, the swaps needed are the 0s inside the block, which is `t` minus the 1s inside it. Take the cheapest start.

Counting the 1s inside each block from scratch is correct, but it is slow. With 100,000 entries and a block up to 50,000 long, that is billions of steps, so the large tests catch it.

## Slide one window across the row

Count the 1s in the first window, of length `t`. Then move the window one step to the right: the entry that enters adds to the count and the entry that leaves takes away from it. Each step changes the count by at most one, so every placement costs one addition and one subtraction. Keep the smallest cost seen.

This is O(n) time and O(1) space. The window must reach the last position too, so the slide runs until the right edge of the window is the last entry of the row.

Take example 1, `data = [1, 1, 0, 1, 0, 0, 0, 1]`. There are `t = 4` ones. The first window `[1, 1, 0, 1]` holds 3 ones, so it costs 1. Sliding right gives these costs in turn: 2, 3, 3 and 3. The cheapest is 1, so the answer is 1.
