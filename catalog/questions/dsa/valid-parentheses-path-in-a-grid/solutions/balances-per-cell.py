def has_valid_path(grid: list[list[str]]) -> bool:
    m, n = len(grid), len(grid[0])
    # balances[i][j]: every balance some path can have after the cell at row i, column j.
    balances = [[set() for _ in range(n)] for _ in range(m)]
    for i in range(m):
        for j in range(n):
            above = balances[i - 1][j] if i > 0 else set()
            left = balances[i][j - 1] if j > 0 else set()
            arriving = {0} if i == 0 and j == 0 else above | left
            change = 1 if grid[i][j] == "(" else -1
            # A balance below zero is a path that has already failed: leave it out.
            after = {b + change for b in arriving if b + change >= 0}
            balances[i][j] = after
    return 0 in balances[m - 1][n - 1]
