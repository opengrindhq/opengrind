def max_sum(grid: list[list[int]], limits: list[int], k: int) -> int:
    left = list(limits)
    used = [[False] * len(row) for row in grid]
    total = 0
    for _ in range(k):
        best = None
        for i, row in enumerate(grid):
            if left[i] == 0:
                continue
            for j, value in enumerate(row):
                if not used[i][j] and (best is None or value > best[0]):
                    best = (value, i, j)
        if best is None:
            break
        value, i, j = best
        used[i][j] = True
        left[i] -= 1
        total += value
    return total
