def find_champion(grid: list[list[int]]) -> int:
    # Wrong on purpose: the check stops one team short, so the last team is never compared.
    n = len(grid)
    for i in range(n):
        if all(grid[i][j] == 1 for j in range(n - 1) if j != i):
            return i
    return -1
