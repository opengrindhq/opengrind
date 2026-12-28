def has_valid_path(grid: list[list[str]]) -> bool:
    m, n = len(grid), len(grid[0])
    # reach[j]: bit b is 1 when some path can have balance b at column j.
    # Before the first cell nothing is open, so only balance 0 is possible.
    reach = [1] + [0] * (n - 1)
    for i in range(m):
        for j in range(n):
            # reach[j] still holds the cell above. Join in the cell to the left.
            if j > 0:
                reach[j] |= reach[j - 1]
            # An open bracket adds one to every balance: move the bits up one place.
            # A closing one moves them down, and bit 0 falls off: it would go below zero.
            if grid[i][j] == "(":
                reach[j] <<= 1
            else:
                reach[j] >>= 1
    return bool(reach[n - 1] & 1)
