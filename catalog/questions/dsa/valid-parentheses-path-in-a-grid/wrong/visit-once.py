def has_valid_path(grid: list[list[str]]) -> bool:
    # Wrong on purpose: each cell is explored only once, whatever balance it was reached with.
    m, n = len(grid), len(grid[0])
    change = {"(": 1, ")": -1}
    seen = set()

    def walk(i: int, j: int, balance: int) -> bool:
        if balance < 0:
            return False
        if i == m - 1 and j == n - 1:
            return balance == 0
        if (i, j) in seen:
            return False
        seen.add((i, j))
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
