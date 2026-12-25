def find_farmland(land: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: finds each group's first cell, then walks diagonally, which only fits squares.
    m, n = len(land), len(land[0])
    groups = []
    for r in range(m):
        for c in range(n):
            above = left = False
            if land[r][c] != 1:
                continue
            if r > 0:
                above = land[r - 1][c] == 1
            if c > 0:
                left = land[r][c - 1] == 1
            if above or left:
                continue
            r2, c2 = r, c
            while r2 + 1 < m and c2 + 1 < n and land[r2 + 1][c2 + 1] == 1:
                r2 += 1
                c2 += 1
            groups.append([r, c, r2, c2])
    return groups
