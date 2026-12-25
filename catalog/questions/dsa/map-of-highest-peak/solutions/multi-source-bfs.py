def highest_peak(is_water: list[list[int]]) -> list[list[int]]:
    m, n = len(is_water), len(is_water[0])
    height = [[-1] * n for _ in range(m)]
    queue = []
    for r in range(m):
        for c in range(n):
            if is_water[r][c] == 1:
                height[r][c] = 0
                queue.append((r, c))
    head = 0  # the front of the queue
    while head < len(queue):
        r, c = queue[head]
        head += 1
        limit = height[r][c] + 1  # the most a neighbour can be
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < m and 0 <= nc < n and height[nr][nc] == -1:
                height[nr][nc] = limit
                queue.append((nr, nc))
    return height
