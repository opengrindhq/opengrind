def equal_pairs(grid: list[list[int]]) -> int:
    n = len(grid)
    count = 0
    for r in range(n):
        for c in range(n):
            same = True
            for k in range(n):
                if grid[r][k] != grid[k][c]:
                    same = False
                    break
            if same:
                count += 1
    return count
