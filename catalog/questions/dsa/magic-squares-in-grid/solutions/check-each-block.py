def num_magic_squares_inside(grid: list[list[int]]) -> int:
    rows, cols = len(grid), len(grid[0])
    count = 0
    for r in range(rows - 2):
        for c in range(cols - 2):
            cells = sorted(grid[r + i][c + j] for i in range(3) for j in range(3))
            if cells != list(range(1, 10)):
                continue
            # With 1 to 9 each used once, every line of a magic square adds to 15.
            lines = [sum(grid[r + i][c:c + 3]) for i in range(3)]
            lines += [sum(grid[r + i][c + j] for i in range(3)) for j in range(3)]
            lines += [grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2],
                      grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c]]
            if all(s == 15 for s in lines):
                count += 1
    return count
