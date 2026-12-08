def has_valid_path(grid: list[list[str]]) -> bool:
    m, n = len(grid), len(grid[0])
    # reach[j] holds, as bits, every balance (opens minus closes) that some path can have at the cell
    # in column j of the row being processed. Bit b is set when balance b is possible.
    reach = [0] * n
    for i in range(m):
        for j in range(n):
            incoming = 1 if i == 0 and j == 0 else 0
            if i > 0:
                incoming |= reach[j]
            if j > 0:
                incoming |= reach[j - 1]
            # A closing bracket drops bit 0, which would mean a negative balance: that path is dead.
            reach[j] = incoming << 1 if grid[i][j] == "(" else incoming >> 1
    return bool(reach[n - 1] & 1)
