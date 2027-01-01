from collections import deque


def max_coins(matrix: list[list[int]]) -> int:
    m, n = len(matrix), len(matrix[0])
    seen = [[False] * n for _ in range(m)]
    queue = deque()
    # Every coin on the edge can be collected first, so all of them start in the queue.
    for r in range(m):
        for c in range(n):
            if matrix[r][c] and (r == 0 or c == 0 or r == m - 1 or c == n - 1):
                seen[r][c] = True
                queue.append((r, c))
    count = 0
    while queue:
        y, x = queue.popleft()
        count += 1
        # Coins on its four sides that aren't collected yet can be collected now.
        joined = [
            (ny, nx)
            for ny, nx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1))
            if 0 <= ny < m and 0 <= nx < n and matrix[ny][nx] and not seen[ny][nx]
        ]
        for ny, nx in joined:
            seen[ny][nx] = True
            queue.append((ny, nx))
    return count
