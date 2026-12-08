from collections import deque


def longest_simple_path(grid, sx, sy, dx, dy):
    # Wrong on purpose: returns the fewest moves to the destination, not the most.
    n = len(grid)
    m = len(grid[0])
    if grid[sx][sy] == 0 or grid[dx][dy] == 0:
        return -1
    dist = {(sx, sy): 0}
    queue = deque([(sx, sy)])
    while queue:
        x, y = queue.popleft()
        if (x, y) == (dx, dy):
            return dist[(x, y)]
        for nx, ny in ((x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1)):
            if 0 <= nx < n and 0 <= ny < m and grid[nx][ny] == 1 and (nx, ny) not in dist:
                dist[(nx, ny)] = dist[(x, y)] + 1
                queue.append((nx, ny))
    return -1
