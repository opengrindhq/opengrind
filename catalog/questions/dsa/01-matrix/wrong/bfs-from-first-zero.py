def update_matrix(mat: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: measures every cell from the first zero found, ignoring the other zeros.
    m, n = len(mat), len(mat[0])
    start = None
    for r in range(m):
        for c in range(n):
            if mat[r][c] == 0 and start is None:
                start = (r, c)
    dist = [[-1] * n for _ in range(m)]
    dist[start[0]][start[1]] = 0
    queue = [start]
    head = 0
    while head < len(queue):
        r, c = queue[head]
        head += 1
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < m and 0 <= nc < n and dist[nr][nc] == -1:
                dist[nr][nc] = dist[r][c] + 1
                queue.append((nr, nc))
    return dist
