def num_magic_squares_inside(grid: list[list[int]]) -> int:
    # Wrong on purpose: the two diagonals are never added up.
    count = 0
    for r in range(len(grid) - 2):
        for c in range(len(grid[0]) - 2):
            cells = sorted(grid[r + i][c + j] for i in range(3) for j in range(3))
            if cells != list(range(1, 10)):
                continue
            lines = [sum(grid[r + i][c:c + 3]) for i in range(3)]
            lines += [sum(grid[r + i][c + j] for i in range(3)) for j in range(3)]
            if all(s == 15 for s in lines):
                count += 1
    return count
