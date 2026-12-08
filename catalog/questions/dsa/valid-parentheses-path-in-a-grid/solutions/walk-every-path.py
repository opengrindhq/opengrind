def has_valid_path(grid: list[list[str]]) -> bool:
    m, n = len(grid), len(grid[0])

    def walk(i: int, j: int, balance: int) -> bool:
        balance += 1 if grid[i][j] == "(" else -1
        if balance < 0:
            return False
        if i == m - 1 and j == n - 1:
            return balance == 0
        if i + 1 < m and walk(i + 1, j, balance):
            return True
        return j + 1 < n and walk(i, j + 1, balance)

    return walk(0, 0, 0)
