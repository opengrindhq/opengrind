def num_magic_squares_inside(grid: list[list[int]]) -> int:
    # Wrong on purpose: the values are never checked to be 1 to 9, only the line sums.
    count = 0
    for r in range(len(grid) - 2):
        for c in range(len(grid[0]) - 2):
            lines = [sum(grid[r + i][c:c + 3]) for i in range(3)]
            lines += [sum(grid[r + i][c + j] for i in range(3)) for j in range(3)]
            lines += [grid[r][c] + grid[r + 1][c + 1] + grid[r + 2][c + 2],
                      grid[r][c + 2] + grid[r + 1][c + 1] + grid[r + 2][c]]
            if all(s == 15 for s in lines):
                count += 1
    return count
