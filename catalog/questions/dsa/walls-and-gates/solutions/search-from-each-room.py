from collections import deque

INF = 2147483647


def fill_distances(rooms):
    m, n = len(rooms), len(rooms[0])
    for i in range(m):
        for j in range(n):
            if rooms[i][j] != INF:
                continue
            seen = {(i, j)}
            queue = deque([(i, j, 0)])
            best = INF
            while queue:
                ci, cj, d = queue.popleft()
                if rooms[ci][cj] == 0:
                    best = d
                    break
                for ni, nj in ((ci + 1, cj), (ci - 1, cj), (ci, cj + 1), (ci, cj - 1)):
                    if 0 <= ni < m and 0 <= nj < n and rooms[ni][nj] != -1 and (ni, nj) not in seen:
                        seen.add((ni, nj))
                        queue.append((ni, nj, d + 1))
            rooms[i][j] = best
