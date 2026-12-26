from collections import deque


def min_cost_to_reach(grid: list[list[int]], x: int, y: int) -> int:
    # Wrong on purpose: every step counts 1, sideways steps included.
    rows, cols = len(grid), len(grid[0])
    if grid[0][0] == 0:
        return -1
    dist = {(0, 0): 0}
    dq = deque([(0, 0)])
    while dq:
        r, c = dq.popleft()
        steps = dist[(r, c)]
        for dr, dc in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] == 1 and (nr, nc) not in dist:
                dist[(nr, nc)] = steps + 1
                dq.append((nr, nc))
    return dist.get((x, y), -1)
