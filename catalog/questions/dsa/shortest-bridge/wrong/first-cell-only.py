from collections import deque


def shortest_bridge(grid):
    # Wrong on purpose: the search starts from the first land cell only, not from the whole first island.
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
    queue = deque([(start, 0)])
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
