def shortest_bridge(grid):
    n = len(grid)
    start = next((r, c) for r in range(n) for c in range(n) if grid[r][c] == 1)
    # flips holds the water cells changed to reach a cell, or -1 before it is reached.
    flips = [[-1] * n for _ in range(n)]
    flips[start[0]][start[1]] = 0
    queue = [start]
    # Collect the first island: every one of its cells joins the queue at 0.
    stack = [start]
    while stack:
        r, c = stack.pop()
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if 0 <= nr < n and 0 <= nc < n and grid[nr][nc] == 1 and flips[nr][nc] < 0:
                flips[nr][nc] = 0
                queue.append((nr, nc))
                stack.append((nr, nc))
    # Grow outward from the whole island at once. Each water cell entered costs one flip.
    head = 0
    while head < len(queue):
        r, c = queue[head]
        head += 1
        for nr, nc in ((r + 1, c), (r - 1, c), (r, c + 1), (r, c - 1)):
            if not (0 <= nr < n and 0 <= nc < n) or flips[nr][nc] >= 0:
                continue
            if grid[nr][nc] == 1:
                return flips[r][c]
            flips[nr][nc] = flips[r][c] + 1
            queue.append((nr, nc))
    return -1
