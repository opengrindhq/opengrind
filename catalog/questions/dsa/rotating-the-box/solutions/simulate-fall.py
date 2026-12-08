def rotate_the_box(box_grid: list[list[str]]) -> list[list[str]]:
    m, n = len(box_grid), len(box_grid[0])
    # Clockwise turn: the cell at row r, column c moves to row c, column m - 1 - r.
    grid = [[box_grid[m - 1 - j][i] for j in range(m)] for i in range(n)]
    moved = True
    while moved:
        moved = False
        # Sweep from the bottom up, so a stone that just fell is not moved again in the same sweep.
        for i in range(n - 2, -1, -1):
            for j in range(m):
                if grid[i][j] == "#" and grid[i + 1][j] == ".":
                    grid[i][j], grid[i + 1][j] = ".", "#"
                    moved = True
    return grid
