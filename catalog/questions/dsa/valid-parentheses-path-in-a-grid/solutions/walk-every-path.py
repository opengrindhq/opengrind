def has_valid_path(grid: list[list[str]]) -> bool:
    m, n = len(grid), len(grid[0])
    change = {"(": 1, ")": -1}

    def walk(i: int, j: int, balance: int) -> bool:
        # balance: brackets opened minus brackets closed, this cell included.
        if balance < 0:
            return False
        if i == m - 1 and j == n - 1:
            return balance == 0
        if i + 1 < m:
            move = "down"
            if walk(i + 1, j, balance + change[grid[i + 1][j]]):
                return True
        if j + 1 < n:
            move = "right"
            if walk(i, j + 1, balance + change[grid[i][j + 1]]):
                return True
        return False

    return walk(0, 0, change[grid[0][0]])
