from collections import deque


def shortest_bridge(grid):
    n = len(grid)
    start = next((r, c) for r in range(n) for c in range(n) if grid[r][c] == 1)
    island = {start}
    stack = [start]
    while stack:
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and grid[nr][nc] == 1 and (nr, nc) not in island:
                island.add((nr, nc))
                stack.append((nr, nc))
    best = None
    for origin in island:
        # A separate search from this one cell, through water only, stopping at the first step onto the other island.
        seen = {origin}
        queue = deque([(origin, 0)])
        found = None
        while queue and found is None:
            (r, c), flips = queue.popleft()
            for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
                if not (0 <= nr < n and 0 <= nc < n) or (nr, nc) in seen or (nr, nc) in island:
                    continue
                if grid[nr][nc] == 1:
                    found = flips
                    break
                seen.add((nr, nc))
                queue.append(((nr, nc), flips + 1))
        if found is not None and (best is None or found < best):
            best = found
    return best
