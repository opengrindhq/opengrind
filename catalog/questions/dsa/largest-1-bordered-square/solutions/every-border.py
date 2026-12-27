def largest1_bordered_square(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    best = 0  # side length of the largest bordered square found so far
    for top in range(rows):
        for left in range(cols):
            room = min(rows - top, cols - left)
            for size in range(best + 1, room + 1):
                bottom, right = top + size - 1, left + size - 1
                top_side = [grid[top][c] for c in range(left, right + 1)]
                bottom_side = [grid[bottom][c] for c in range(left, right + 1)]
                left_side = [grid[r][left] for r in range(top, bottom + 1)]
                right_side = [grid[r][right] for r in range(top, bottom + 1)]
                bordered = all(top_side + bottom_side + left_side + right_side)
                if bordered:
                    best = size
    return best * best
