def find_farmland(land: list[list[int]]) -> list[list[int]]:
    m, n = len(land), len(land[0])
    seen = [[False] * n for _ in range(m)]
    groups = []
    for r in range(m):
        for c in range(n):
            if land[r][c] != 1 or seen[r][c]:
                continue
            seen[r][c] = True
            stack = [(r, c)]
            r1, c1, r2, c2 = r, c, r, c
            while stack:
                y, x = stack.pop()
                r1, c1 = min(r1, y), min(c1, x)
                r2, c2 = max(r2, y), max(c2, x)
                for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                    if 0 <= ny < m and 0 <= nx < n and land[ny][nx] == 1 and not seen[ny][nx]:
                        seen[ny][nx] = True
                        stack.append((ny, nx))
            groups.append([r1, c1, r2, c2])
    return groups
