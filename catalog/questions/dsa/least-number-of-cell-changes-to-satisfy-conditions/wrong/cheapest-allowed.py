def minimum_operations(grid: list[list[int]]) -> int:
    # Wrong on purpose: each column takes its cheapest digit that differs from the column before, never looking ahead.
    rows, cols = len(grid), len(grid[0])
    before = -1
    total = 0
    for j in range(cols):
        changes = [rows] * 10
        for row in grid:
            changes[row[j]] -= 1
        pick = -1
        for v in range(10):
            if v != before and (pick == -1 or changes[v] < changes[pick]):
                pick = v
        total += changes[pick]
        before = pick
    return total
