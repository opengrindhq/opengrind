def possible_to_stamp(grid: list[list[int]], stamp_height: int, stamp_width: int) -> bool:
    m, n = len(grid), len(grid[0])
    h, w = stamp_height, stamp_width
    covered = [[False] * n for _ in range(m)]
    # Try every place a stamp can go, and mark its cells when it is fully empty.
    for i in range(m - h + 1):
        for j in range(n - w + 1):
            if all(grid[r][c] == 0 for r in range(i, i + h) for c in range(j, j + w)):
                for r in range(i, i + h):
                    for c in range(j, j + w):
                        covered[r][c] = True
    return all(covered[r][c] or grid[r][c] == 1 for r in range(m) for c in range(n))
