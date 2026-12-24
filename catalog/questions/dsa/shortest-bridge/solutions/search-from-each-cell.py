from collections import deque


def shortest_bridge(grid):
    n = len(grid)
    start = next((r, c) for r in range(n) for c in range(n) if grid[r][c] == 1)
    # Collect the first island.
    mine = [[False] * n for _ in range(n)]
    mine[start[0]][start[1]] = True
    island = [start]
    stack = [start]
    while stack:
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and grid[nr][nc] == 1 and not mine[nr][nc]:
                mine[nr][nc] = True
                island.append((nr, nc))
                stack.append((nr, nc))
    best = -1
    for origin in island:
        # A separate search from this one cell, through water only, stopping at the first step onto the other island.
        seen = {origin}
        queue = deque([(origin, 0)])
        found = -1
        while queue and found < 0:
            (r, c), flips = queue.popleft()
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if not (0 <= nr < n and 0 <= nc < n) or mine[nr][nc] or (nr, nc) in seen:
                    continue
                if grid[nr][nc] == 1:
                    found = flips
                    break
                seen.add((nr, nc))
                queue.append(((nr, nc), flips + 1))
        if found >= 0 and (best < 0 or found < best):
            best = found
    return best
