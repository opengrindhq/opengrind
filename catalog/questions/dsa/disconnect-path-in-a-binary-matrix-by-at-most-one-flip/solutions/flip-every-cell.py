def reach(grid: list[list[int]], m: int, n: int) -> list[list[bool]]:
    # Every cell a route of 1s from the top-left corner can get to, row by row.
    seen = [[False] * n for _ in range(m)]
    seen[0][0] = True
    for i in range(m):
        for j in range(n):
            if grid[i][j] == 1 and ((i > 0 and seen[i - 1][j]) or (j > 0 and seen[i][j - 1])):
                seen[i][j] = True
    return seen


def is_possible_to_cut_path(grid: list[list[int]]) -> bool:
    m, n = len(grid), len(grid[0])
    reached = reach(grid, m, n)
    if not reached[m - 1][n - 1]:
        return True
    for i in range(m):
        for j in range(n):
            if (i, j) in ((0, 0), (m - 1, n - 1)):
                continue
            grid[i][j] ^= 1
            reached = reach(grid, m, n)
            grid[i][j] ^= 1
            if not reached[m - 1][n - 1]:
                return True
    return False
