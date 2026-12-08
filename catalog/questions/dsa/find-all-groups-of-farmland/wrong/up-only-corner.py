def find_farmland(land: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: a group starts at any farmland cell with no farmland above it, ignoring the left.
    m, n = len(land), len(land[0])
    groups = []
    for r in range(m):
        for c in range(n):
            if land[r][c] != 1:
                continue
            if r > 0 and land[r - 1][c] == 1:
                continue
            r2 = r
            while r2 + 1 < m and land[r2 + 1][c] == 1:
                r2 += 1
            c2 = c
            while c2 + 1 < n and land[r][c2 + 1] == 1:
                c2 += 1
            groups.append([r, c, r2, c2])
    return groups
