def minimum_operations(grid: list[list[int]]) -> int:
    # Wrong on purpose: each column is made one value on its own, forgetting that neighbouring columns must differ.
    rows, cols = len(grid), len(grid[0])
    picks = []
    total = 0
    for j in range(cols):
        changes = [rows] * 10
        for row in grid:
            changes[row[j]] -= 1
        pick = changes.index(min(changes))
        picks.append(pick)
        total += changes[pick]
    return total
