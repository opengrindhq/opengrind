from collections import deque


def longest_increasing_path(matrix: list[list[int]]) -> int:
    m, n = len(matrix), len(matrix[0])
    steps = [(1, 0), (-1, 0), (0, 1), (0, -1)]
    # pending[i][j] counts the smaller neighbours that are not yet done with cell (i, j).
    pending = [[0] * n for _ in range(m)]
    for i in range(m):
        for j in range(n):
            for di, dj in steps:
                a, b = i + di, j + dj
                if 0 <= a < m and 0 <= b < n and matrix[a][b] < matrix[i][j]:
                    pending[i][j] += 1
    # length[i][j] is the longest path that ends at (i, j), counting the cell itself.
    length = [[1] * n for _ in range(m)]
    queue = deque((i, j) for i in range(m) for j in range(n) if pending[i][j] == 0)
    best = 1
    while queue:
        i, j = queue.popleft()
        best = max(best, length[i][j])
        for di, dj in steps:
            a, b = i + di, j + dj
            if 0 <= a < m and 0 <= b < n and matrix[a][b] > matrix[i][j]:
                length[a][b] = max(length[a][b], length[i][j] + 1)
                pending[a][b] -= 1
                if pending[a][b] == 0:
                    queue.append((a, b))
    return best
