def update_matrix(mat: list[list[int]]) -> list[list[int]]:
    m, n = len(mat), len(mat[0])
    result = [[0] * n for _ in range(m)]
    for r in range(m):
        for c in range(n):
            if mat[r][c] == 0:
                continue
            seen = {(r, c)}
            frontier = [(r, c)]
            steps = 0
            while not any(mat[y][x] == 0 for y, x in frontier):
                steps += 1
                nxt = []
                for y, x in frontier:
                    for ny, nx in ((y - 1, x), (y + 1, x), (y, x - 1), (y, x + 1)):
                        if 0 <= ny < m and 0 <= nx < n and (ny, nx) not in seen:
                            seen.add((ny, nx))
                            nxt.append((ny, nx))
                frontier = nxt
            result[r][c] = steps
    return result
