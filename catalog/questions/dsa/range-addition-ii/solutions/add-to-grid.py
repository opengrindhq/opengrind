def max_count(m: int, n: int, ops: list[list[int]]) -> int:
    grid = [[0] * n for _ in range(m)]
    for a, b in ops:
        for r in range(a):
            for c in range(b):
                grid[r][c] += 1
    most = 0
    count = 0
    for row in grid:
        for value in row:
            if value > most:
                most = value
                count = 0
            if value == most:
                count += 1
    return count
