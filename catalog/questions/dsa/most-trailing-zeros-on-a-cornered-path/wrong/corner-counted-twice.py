def max_trailing_zeros(grid: list[list[int]]) -> int:
    # Wrong on purpose: the two runs of a corner both include the corner cell, and it is added twice.
    m, n = len(grid), len(grid[0])
    SHIFT = 1 << 20
    pack = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            twos = fives = 0
            v = grid[r][c]
            while v % 2 == 0:
                v //= 2
                twos += 1
            v = grid[r][c]
            while v % 5 == 0:
                v //= 5
                fives += 1
            pack[r][c] = twos * SHIFT + fives
    up = [[0] * n for _ in range(m)]
    left = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            up[r][c] = pack[r][c] + (up[r - 1][c] if r > 0 else 0)
            left[r][c] = pack[r][c] + (left[r][c - 1] if c > 0 else 0)
    down = [[0] * n for _ in range(m)]
    right = [[0] * n for _ in range(m)]
    for r in reversed(range(m)):
        for c in reversed(range(n)):
            down[r][c] = pack[r][c] + (down[r + 1][c] if r + 1 < m else 0)
            right[r][c] = pack[r][c] + (right[r][c + 1] if c + 1 < n else 0)
    best = 0
    for r in range(m):
        for c in range(n):
            for vertical in (up[r][c], down[r][c]):
                for horizontal in (left[r][c], right[r][c]):
                    total = vertical + horizontal
                    best = max(best, min(total // SHIFT, total % SHIFT))
    return best
