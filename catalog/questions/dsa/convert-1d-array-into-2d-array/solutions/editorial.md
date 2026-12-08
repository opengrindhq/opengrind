## Cut the list into rows

The grid needs exactly m times n cells, and every element must go in one of them. So the first check is the count. If the list length is not m times n, no grid fits, and the answer is an empty list.

If the count matches, the grid is just the list cut into pieces. The first n elements are the top row, the next n are the second row, and so on. Row i starts at position i times n in the list, and runs for n elements.

Take `[7, 8, 9, 10, 11, 12]` with m = 3 and n = 2. The count is 6, which is 3 times 2, so the grid fits. Row 0 starts at position 0 and holds 7 and 8. Row 1 starts at position 2 and holds 9 and 10. Row 2 starts at position 4 and holds 11 and 12. The grid is `[[7, 8], [9, 10], [11, 12]]`.

Each cell is written once, so the work is O(m n) time. The output itself is m n cells, so the space is O(m n) as well.
