def has_valid_path(grid: list[list[str]]) -> bool:
    # Wrong on purpose: each cell is explored only once, whatever balance it was reached with.
    m, n = len(grid), len(grid[0])
    seen = set()

    def walk(i: int, j: int, balance: int) -> bool:
        balance += 1 if grid[i][j] == "(" else -1
        if balance < 0:
            return False
        if i == m - 1 and j == n - 1:
            return balance == 0
        if (i, j) in seen:
            return False
        seen.add((i, j))
        if i + 1 < m and walk(i + 1, j, balance):
            return True
        return j + 1 < n and walk(i, j + 1, balance)

    return walk(0, 0, 0)
