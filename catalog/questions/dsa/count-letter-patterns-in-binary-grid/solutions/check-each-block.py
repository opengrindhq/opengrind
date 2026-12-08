def count_isolated_letters(grid: list[list[int]]) -> list[int]:
    m, n = len(grid), len(grid[0])
    letters = {'101111101': 0, '111010111': 1, '111010010': 2}
    border = [(-1, 0), (-1, 1), (-1, 2), (3, 0), (3, 1), (3, 2), (0, -1), (1, -1), (2, -1), (0, 3), (1, 3), (2, 3)]
    counts = [0, 0, 0]
    for r in range(m - 2):
        for c in range(n - 2):
            key = ''.join(str(grid[r + dr][c + dc]) for dr in range(3) for dc in range(3))
            if key not in letters:
                continue
            alone = True
            for dr, dc in border:
                x, y = r + dr, c + dc
                if 0 <= x < m and 0 <= y < n and grid[x][y] == 1:
                    alone = False
            if alone:
                counts[letters[key]] += 1
    return counts
