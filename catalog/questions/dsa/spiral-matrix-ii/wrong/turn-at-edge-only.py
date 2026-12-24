def generate_matrix(n: int) -> list[list[int]]:
    grid = [[0] * n for _ in range(n)]
    # Wrong on purpose: turns only when the next cell is off the grid, so the walk runs back over filled cells.
    steps = [(0, 1), (1, 0), (0, -1), (-1, 0)]
    row, col, d = 0, 0, 0
    for value in range(1, n * n + 1):
        grid[row][col] = value
        dr, dc = steps[d]
        nr, nc = row + dr, col + dc
        if not (0 <= nr < n and 0 <= nc < n):
            d = (d + 1) % 4
            dr, dc = steps[d]
        row, col = row + dr, col + dc
    return grid
