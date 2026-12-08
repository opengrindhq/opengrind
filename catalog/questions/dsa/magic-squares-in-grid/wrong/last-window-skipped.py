def num_magic_squares_inside(grid: list[list[int]]) -> int:
    # Wrong on purpose: the loops stop one row and one column short, so the last window is never tried.
    count = 0
    for r in range(len(grid) - 3):
        for c in range(len(grid[0]) - 3):
            cells = sorted(grid[r + i][c + j] for i in range(3) for j in range(3))
            if cells != list(range(1, 10)):
                continue
            lines = [sum(grid[r + i][c:c + 3]) for i in range(3)]
            lines += [sum(grid[r + i][c + j] for i in range(3)) for j in range(3)]
            lines += [grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2],
                      grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c]]
            if all(s == 15 for s in lines):
                count += 1
    return count
