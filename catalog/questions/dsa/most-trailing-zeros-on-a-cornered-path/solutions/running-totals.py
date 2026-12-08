def max_trailing_zeros(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    # Each cell packs its count of 2s above its count of 5s, so one addition adds both counts.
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
    # Running totals of each cell's run going up, left, down and right, the cell included.
    up = [[0] * n for _ in range(m)]
    left = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            above = up[r - 1][c] if r > 0 else 0
            before = left[r][c - 1] if c > 0 else 0
            up[r][c] = pack[r][c] + above
            left[r][c] = pack[r][c] + before
    down = [[0] * n for _ in range(m)]
    right = [[0] * n for _ in range(m)]
    for r in reversed(range(m)):
        for c in reversed(range(n)):
            below = down[r + 1][c] if r + 1 < m else 0
            after = right[r][c + 1] if c + 1 < n else 0
            down[r][c] = pack[r][c] + below
            right[r][c] = pack[r][c] + after
    best = 0
    for r in range(m):
        for c in range(n):
            for vertical in (up[r][c], down[r][c]):
                for horizontal in (left[r][c], right[r][c]):
                    # Both runs include the corner cell, so take it out once.
                    total = vertical + horizontal - pack[r][c]
                    best = max(best, min(total // SHIFT, total % SHIFT))
    return best
