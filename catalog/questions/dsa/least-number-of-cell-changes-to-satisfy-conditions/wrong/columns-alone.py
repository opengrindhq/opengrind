from collections import Counter


def minimum_operations(grid: list[list[int]]) -> int:
    # Wrong on purpose: each column is made one value on its own, forgetting that neighbouring columns must differ.
    rows, cols = len(grid), len(grid[0])
    total = 0
    for j in range(cols):
        counts = Counter(grid[i][j] for i in range(rows))
        total += rows - max(counts.values())
    return total
