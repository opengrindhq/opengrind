def flood_fill(image: list[list[int]], sr: int, sc: int, color: int) -> list[list[int]]:
    old = image[sr][sc]
    if old == color:
        return image
    m, n = len(image), len(image[0])
    inside = [[False] * n for _ in range(m)]
    inside[sr][sc] = True
    changed = True
    while changed:
        joined = []  # The cells this scan adds to the region.
        for r in range(m):
            for c in range(n):
                if inside[r][c] or image[r][c] != old:
                    continue
                if ((r > 0 and inside[r - 1][c]) or (r + 1 < m and inside[r + 1][c])
                        or (c > 0 and inside[r][c - 1]) or (c + 1 < n and inside[r][c + 1])):
                    inside[r][c] = True
                    joined.append((r, c))
        changed = len(joined) > 0
    for r in range(m):
        for c in range(n):
            if inside[r][c]:
                image[r][c] = color
    return image
