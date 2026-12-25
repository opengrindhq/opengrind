def has_company(grid, i, j):
    # Look along row i, then down column j, for a server other than this one.
    for c in range(len(grid[0])):
        if c != j and grid[i][c] == 1:
            return True
    for r in range(len(grid)):
        if r != i and grid[r][j] == 1:
            return True
    return False


def count_servers(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    total = 0
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1 and has_company(grid, i, j):
                total += 1
    return total
