from collections import deque


def highest_ranked_k_items(grid: list[list[int]], pricing: list[int], start: list[int], k: int) -> list[list[int]]:
    m, n = len(grid), len(grid[0])
    low, high = pricing
    dist = [[-1] * n for _ in range(m)]
    dist[start[0]][start[1]] = 0
    queue = deque([(start[0], start[1])])
    found = []
    while queue:
        r, c = queue.popleft()
        steps = dist[r][c]
        price = grid[r][c]
        if low <= price <= high:
            found.append((steps, price, r, c))
        for nr, nc in ((r - 1, c), (r + 1, c), (r, c - 1), (r, c + 1)):
            if 0 <= nr < m and 0 <= nc < n and grid[nr][nc] != 0 and dist[nr][nc] < 0:
                dist[nr][nc] = steps + 1
                queue.append((nr, nc))
    found.sort()
    result = []
    for i in range(min(k, len(found))):
        _, _, row, col = found[i]
        result.append([row, col])
    return result
