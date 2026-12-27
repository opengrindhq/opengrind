from collections import deque


def min_moves(grid: list[list[int]], depot: list[int], customer: list[int], battery: int, vouchers: int) -> int:
    # Wrong on purpose: spending a voucher joins the back of the queue and counts as one move.
    rows, cols = len(grid), len(grid[0])
    goal = (customer[0], customer[1])
    start = (depot[0], depot[1], battery, vouchers)
    dist = {start: 0}
    queue = deque([start])
    while queue:
        state = queue.popleft()
        r, c, b, v = state
        d = dist[state]
        if (r, c) == goal:
            return d
        steps = []
        if v > 0 and b < battery:
            steps.append((r, c, battery, v - 1))
        if b > 0:
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                nr, nc = r + dr, c + dc
                if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != 1:
                    steps.append((nr, nc, battery if grid[nr][nc] == 2 else b - 1, v))
        for nxt in steps:
            if nxt not in dist:
                dist[nxt] = d + 1
                queue.append(nxt)
    return -1
