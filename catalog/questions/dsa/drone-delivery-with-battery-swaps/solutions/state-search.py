from collections import deque

STEPS = ((1, 0), (-1, 0), (0, 1), (0, -1))


def min_moves(grid: list[list[int]], depot: list[int], customer: list[int], battery: int, vouchers: int) -> int:
    rows, cols = len(grid), len(grid[0])
    goal = (customer[0], customer[1])
    start = (depot[0], depot[1], battery, vouchers)  # row, column, battery left, vouchers left
    dist = {start: 0}
    queue = deque([start])
    while queue:
        r, c, b, v = queue.popleft()
        d = dist[r, c, b, v]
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
        # A move enters a neighbour that is no wall. A kiosk fills the battery, any other cell leaves one unit less.
        moves = [(r + dr, c + dc, battery if grid[r + dr][c + dc] == 2 else b - 1, v) for dr, dc in STEPS
                 if 0 <= r + dr < rows and 0 <= c + dc < cols and grid[r + dr][c + dc] != 1]
        for nxt in moves:
            if dist.get(nxt, d + 2) > d + 1:
                dist[nxt] = d + 1
                queue.append(nxt)
    return -1
