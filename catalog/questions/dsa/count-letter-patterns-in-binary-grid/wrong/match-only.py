def count_isolated_letters(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: counts every matching block and ignores the cells around it.
    m, n = len(grid), len(grid[0])
    letters = {'101111101': 0, '111010111': 1, '111010010': 2}
    counts = [0, 0, 0]
    for r in range(m - 2):
        for c in range(n - 2):
            key = ''.join(str(grid[r + dr][c + dc]) for dr in range(3) for dc in range(3))
            if key in letters:
                counts[letters[key]] += 1
    return counts
