from collections import deque


def max_coins(matrix: list[list[int]]) -> int:
    m, n = len(matrix), len(matrix[0])
    seen = [[False] * n for _ in range(m)]
    queue = deque()
    for r in range(m):
        for c in range(n):
            if matrix[r][c] and (r == 0 or c == 0 or r == m - 1 or c == n - 1):
                seen[r][c] = True
                queue.append((r, c))
    count = 0
    while queue:
        r, c = queue.popleft()
        count += 1
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < m and 0 <= nc < n and matrix[nr][nc] and not seen[nr][nc]:
                seen[nr][nc] = True
                queue.append((nr, nc))
    return count
