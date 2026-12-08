def has_valid_path(grid: list[list[str]]) -> bool:
    # Wrong on purpose: tracks every balance a path can reach, but lets it dip below zero.
    m, n = len(grid), len(grid[0])
    reach = [set() for _ in range(n)]
    for i in range(m):
        for j in range(n):
            incoming = {0} if i == 0 and j == 0 else set()
            if i > 0:
                incoming |= reach[j]
            if j > 0:
                incoming |= reach[j - 1]
            step = 1 if grid[i][j] == "(" else -1
            reach[j] = {b + step for b in incoming}
    return 0 in reach[n - 1]
