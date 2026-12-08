## Walk out from each cell

For each cell, test the rings around it one at a time. Ring `k` is the four cells `k` steps up, down, left and right. A plus sign of order `k + 1` needs the centre and rings 1 to `k` to hold ones. So keep growing while the next ring fits in the grid and is all ones, and remember the largest order seen.

This is correct. A cell in a wide clear area checks many rings, so the time is O(n³) in the worst case. With n at most 500 the limits allow it, so it is a fair first answer. The space is O(1). The counting method below does the same job in O(n²), and it is the one to give.

## Count the ones in four directions

For each cell, count the consecutive ones going up, down, left and right, the cell itself included. Each count is the neighbour's count plus one, so four passes over the grid give every cell all four counts. Up and left are filled from the top left, and down and right from the bottom right.

The order at a cell is the smallest of its four counts. The centre counts once in each direction, so a lone 1 has order 1. An arm of length `k - 1` gives a count of `k`.

Take `n = 4` with mines at `(0, 0)` and `(3, 3)`. For the centre at row 1, column 1: going up there are 2 ones (rows 1 and 0), going down 3 (rows 1 to 3), going left 2 (columns 1 and 0), and going right 3 (columns 1 to 3). The smallest is 2, so this centre has order 2. Taking the largest over all cells gives the answer, 2.

The time is O(n²) and the space is O(n²).
