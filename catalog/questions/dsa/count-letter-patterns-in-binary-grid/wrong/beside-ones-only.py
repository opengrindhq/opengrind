def count_isolated_letters(grid: list[list[int]]) -> list[int]:
    # Wrong on purpose: looks only beside the letter's own 1s, so a 1 beside one of its 0s is missed.
    m, n = len(grid), len(grid[0])
    letters = {'101111101': 0, '111010111': 1, '111010010': 2}
    border = [(-1, 0), (-1, 1), (-1, 2), (3, 0), (3, 1), (3, 2), (0, -1), (1, -1), (2, -1), (0, 3), (1, 3), (2, 3)]
    counts = [0, 0, 0]
    for r in range(m - 2):
        for c in range(n - 2):
            key = ''.join(str(grid[r + dr][c + dc]) for dr in range(3) for dc in range(3))
            letter = letters.get(key, -1)
            if letter < 0:
                continue
            touching = []  # the 1s beside the block, at most 12
            for dr, dc in border:
                x, y = r + dr, c + dc
                inner = grid[r + min(max(dr, 0), 2)][c + min(max(dc, 0), 2)]
                if inner == 1 and 0 <= x < m and 0 <= y < n and grid[x][y] == 1:
                    touching.append((x, y))
            if not touching:
                counts[letter] += 1
    return counts
