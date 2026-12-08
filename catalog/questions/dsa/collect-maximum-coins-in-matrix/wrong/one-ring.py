def max_coins(matrix: list[list[int]]) -> int:
    # Wrong on purpose: collect the boundary coins and the coins touching them, then stop.
    m, n = len(matrix), len(matrix[0])
    picked = set()
    for r in range(m):
        for c in range(n):
            if matrix[r][c] and (r in (0, m - 1) or c in (0, n - 1)):
                picked.add((r, c))
                for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < m and 0 <= nc < n and matrix[nr][nc]:
                        picked.add((nr, nc))
    return len(picked)
