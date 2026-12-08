## Total the sizes, and keep one cell negative only when the count is odd

A move flips two cells. Flipping two positives adds 2 to the count of negatives, flipping two negatives takes 2 away, and flipping one of each leaves it the same. So the count changes by 0 or by 2, and its parity never changes. Flipping along a path of neighbouring cells changes only the two ends of the path, so any two cells can have their signs flipped together. So a grid with an even number of negative cells can be made all positive, and a grid with an odd number always keeps one cell with a minus sign (a zero cell can hold it for free).

Work out the total size first: add up the absolute value of every cell. If the count of negative cells is even, that total is the answer. If the count is odd, one cell must stay negative, and it costs twice its size, because it is subtracted instead of added. Choose the cell with the smallest size in the whole grid, so the loss is as small as possible. A zero cell makes the loss zero.

Walk through the first example, `[[2, -3], [4, 1]]`. The sizes are 2, 3, 4 and 1, which add up to 10. There is one negative cell, so the count is odd. The smallest size is 1, so the answer is 10 - 2 × 1 = 8.

Complexity: O(n²) time to look at each of the n² cells once, and O(1) extra space. The total can reach about 6 × 10⁹, so it must be held in a 64-bit integer.
