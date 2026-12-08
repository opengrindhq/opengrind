def longest_line(mat):
    m, n = len(mat), len(mat[0])
    directions = [(0, 1), (1, 0), (1, 1), (1, -1)]
    best = 0
    for i in range(m):
        for j in range(n):
            if mat[i][j] != 1:
                continue
            for di, dj in directions:
                length = 0
                r, c = i, j
                while 0 <= r < m and 0 <= c < n and mat[r][c] == 1:
                    length += 1
                    r += di
                    c += dj
                best = max(best, length)
    return best
