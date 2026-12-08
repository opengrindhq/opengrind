from collections import deque


def shortest_bridge(grid):
    n = len(grid)
    start = next((r, c) for r in range(n) for c in range(n) if grid[r][c] == 1)
    # Collect the first island.
    island = {start}
    stack = [start]
    while stack:
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and grid[nr][nc] == 1 and (nr, nc) not in island:
                island.add((nr, nc))
                stack.append((nr, nc))
    # Grow outward from every cell of that island at once. Each water cell entered costs one flip.
    queue = deque((cell, 0) for cell in island)
    seen = set(island)
    while queue:
        (r, c), flips = queue.popleft()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if not (0 <= nr < n and 0 <= nc < n) or (nr, nc) in seen:
                continue
            if grid[nr][nc] == 1:
                return flips
            seen.add((nr, nc))
            queue.append(((nr, nc), flips + 1))
    return -1
