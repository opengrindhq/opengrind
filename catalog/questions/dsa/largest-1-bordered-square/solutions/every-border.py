def largest1_bordered_square(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    best = 0
    for top in range(rows):
        for left in range(cols):
            for size in range(best + 1, min(rows - top, cols - left) + 1):
                bottom, right = top + size - 1, left + size - 1
                ring = [grid[top][c] for c in range(left, right + 1)]
                ring += [grid[bottom][c] for c in range(left, right + 1)]
                ring += [grid[r][left] for r in range(top, bottom + 1)]
                ring += [grid[r][right] for r in range(top, bottom + 1)]
                if all(ring):
                    best = size
    return best * best
