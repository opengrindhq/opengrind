from collections import deque


def min_journey(grid: list[list[str]]) -> int:
    # Wrong on purpose: the loaded leg gets the same four-way search as the first leg.
    n, m = len(grid), len(grid[0])
    # Where each letter is. Only the entries for S, P and D are used.
    spots = {grid[r][c]: (r, c) for r in range(n) for c in range(m)}

    def distances(start):
        dist = [[-1] * m for _ in range(n)]
        dist[start[0]][start[1]] = 0
        queue = deque([start])
        while queue:
            r, c = queue.popleft()
            fresh = [(r + dr, c + dc) for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1))
                     if 0 <= r + dr < n and 0 <= c + dc < m
                     and dist[r + dr][c + dc] < 0 and grid[r + dr][c + dc] != '#']
            for nr, nc in fresh:
                dist[nr][nc] = dist[r][c] + 1
            queue.extend(fresh)
        return dist

    to_pickup = distances(spots['S'])
    pr, pc = spots['P']
    er, ec = spots['D']
    if to_pickup[pr][pc] < 0:
        return -1
    from_pickup = distances(spots['P'])
    if from_pickup[er][ec] < 0:
        return -1
    return to_pickup[pr][pc] + from_pickup[er][ec]
