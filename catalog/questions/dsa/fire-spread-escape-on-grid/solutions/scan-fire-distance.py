def escape_time(grid: list[list[int]], x: int, y: int) -> int:
    n, m = len(grid), len(grid[0])
    never = n * m + 1
    burning = [(r, c) for r in range(n) for c in range(m) if grid[r][c] == 0]

    def fire_time(r: int, c: int) -> int:
        # Nothing blocks the fire, so a cell's fire time is the number of steps to the nearest burning cell.
        if not burning:
            return never
        away = [abs(r - br) + abs(c - bc) for br, bc in burning]
        return min(away)

    dist = [[-1] * m for _ in range(n)]
    dist[x][y] = 0
    queue = [(x, y)]
    head = 0
    while head < len(queue):
        r, c = queue[head]
        head += 1
        on_edge = r in (0, n - 1) or c in (0, m - 1)
        is_corner = r in (0, n - 1) and c in (0, m - 1)
        if on_edge and not is_corner:
            return dist[r][c]
        arrival = dist[r][c] + 1
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < m and dist[nr][nc] == -1 and arrival < fire_time(nr, nc):
                dist[nr][nc] = arrival
                queue.append((nr, nc))
    return -1
