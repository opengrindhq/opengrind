def equal_pairs(grid: list[list[int]]) -> int:
    # Wrong on purpose: the order of the numbers is ignored, so sorted copies are compared.
    n = len(grid)
    count = 0
    for r in range(n):
        row = sorted(grid[r])
        for c in range(n):
            if row == sorted(grid[k][c] for k in range(n)):
                count += 1
    return count
