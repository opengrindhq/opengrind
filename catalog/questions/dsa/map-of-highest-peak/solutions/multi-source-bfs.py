from collections import deque


def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    m, n = len(is_water), len(is_water[0])
    height = [[-1] * n for _ in range(m)]
    queue = deque()
    for i in range(m):
        for j in range(n):
            if is_water[i][j] == 1:
                height[i][j] = 0
                queue.append((i, j))
    while queue:
        i, j = queue.popleft()
        for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            x, y = i + di, j + dj
            if 0 <= x < m and 0 <= y < n and height[x][y] == -1:
                height[x][y] = height[i][j] + 1
                queue.append((x, y))
    return height
