def largest_square_pair(grid: list[list[bool]]) -> int:
    rows, cols = len(grid), len(grid[0])
    for side in range(min(rows, cols), 0, -1):
        # Every usable square of this side, as the row and column of its top-left cell.
        squares = [(r, c) for r in range(rows - side + 1) for c in range(cols - side + 1)
                   if all(grid[i][j] for i in range(r, r + side) for j in range(c, c + side))]
        for second in range(len(squares)):
            for first in range(second):
                r1, c1 = squares[first]
                r2, c2 = squares[second]
                row_gap = r2 - r1
                col_gap = abs(c2 - c1)
                apart = row_gap >= side or col_gap >= side
                if apart:
                    return side
    return 0
