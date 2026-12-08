def update_matrix(mat: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: a single pass from the top left, so zeros below or to the right never count.
    m, n = len(mat), len(mat[0])
    inf = 10 ** 9
    dist = [[0 if mat[r][c] == 0 else inf for c in range(n)] for r in range(m)]
    for r in range(m):
        for c in range(n):
            if dist[r][c] == 0:
                continue
            up = dist[r - 1][c] if r > 0 else inf
            left = dist[r][c - 1] if c > 0 else inf
            dist[r][c] = min(dist[r][c], min(up, left) + 1)
    return dist
