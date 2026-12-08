from collections import deque


def min_moves(grid: list[list[int]], depot: list[int], customer: list[int], battery: int, vouchers: int) -> int:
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
        # Spending a voucher takes no move, so its result goes to the front.
        if v > 0 and b < battery:
            nxt = (r, c, battery, v - 1)
            if dist.get(nxt, d + 1) > d:
                dist[nxt] = d
                queue.appendleft(nxt)
        if b == 0:
            continue
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != 1:
                nb = battery if grid[nr][nc] == 2 else b - 1
                nxt = (nr, nc, nb, v)
                if dist.get(nxt, d + 2) > d + 1:
                    dist[nxt] = d + 1
                    queue.append(nxt)
    return -1
