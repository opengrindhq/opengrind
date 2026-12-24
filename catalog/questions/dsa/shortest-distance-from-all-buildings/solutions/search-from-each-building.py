def shortest_distance(grid):
    m, n = len(grid), len(grid[0])
    total = [[0] * n for _ in range(m)]  # the distances added up so far
    reach = [[0] * n for _ in range(m)]  # how many buildings have reached the cell
    buildings = []
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 1:
                buildings.append((r, c))

    for br, bc in buildings:
        dist = [[-1] * n for _ in range(m)]
        dist[br][bc] = 0
        queue = [(br, bc)]
        for x, y in queue:  # front to back, while new cells join the back
            steps = dist[x][y] + 1
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if 0 <= nx < m and 0 <= ny < n and grid[nx][ny] == 0 and dist[nx][ny] == -1:
                    dist[nx][ny] = steps
                    total[nx][ny] += steps
                    reach[nx][ny] += 1
                    queue.append((nx, ny))

    best = -1
    for r in range(m):
        for c in range(n):
            if grid[r][c] == 0 and reach[r][c] == len(buildings):
                if best == -1 or total[r][c] < best:
                    best = total[r][c]
    return best
