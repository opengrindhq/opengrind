def max_distance(grid: list[list[int]]) -> int:
    n = len(grid)
    dist = [[-1] * n for _ in range(n)]
    queue = []
    for r in range(n):
        for c in range(n):
            if grid[r][c] == 1:
                dist[r][c] = 0
                queue.append((r, c))
    if not queue or len(queue) == n * n:
        return -1
    farthest = 0
    head = 0  # the front of the queue
    while head < len(queue):
        r, c = queue[head]
        head += 1
        distance = dist[r][c] + 1
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and dist[nr][nc] == -1:
                dist[nr][nc] = distance
                farthest = max(farthest, distance)
                queue.append((nr, nc))
    return farthest
