def count_isolated_letters(grid: list[list[int]]) -> list[int]:
    m, n = len(grid), len(grid[0])
    letters = ['101111101', '111010111', '111010010']
    border = [(-1, 0), (-1, 1), (-1, 2), (3, 0), (3, 1), (3, 2), (0, -1), (1, -1), (2, -1), (0, 3), (1, 3), (2, 3)]
    counts = [0, 0, 0]
    for k in range(3):
        found = []  # top-left corners of every block that is letter k
        for r in range(m - 2):
            for c in range(n - 2):
                key = ''.join(str(grid[r + dr][c + dc]) for dr in range(3) for dc in range(3))
                if key == letters[k]:
                    found.append((r, c))
        for r, c in found:
            touching = []  # the 1s beside the block, at most 12
            for dr, dc in border:
                x, y = r + dr, c + dc
                if 0 <= x < m and 0 <= y < n and grid[x][y] == 1:
                    touching.append((x, y))
            if not touching:
                counts[k] += 1
    return counts
