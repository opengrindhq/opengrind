from collections import deque


def fewest_moves(grid: list[list[int]], battery: int, vouchers: int) -> int:
    # Wrong on purpose: each cell is visited once, and a voucher is spent at the first kiosk that can take it.
    rows, cols = len(grid), len(grid[0])
    seen = {(0, 0)}
    queue = deque([(0, 0, battery, vouchers, 0)])
    while queue:
        r, c, charge, spare, steps = queue.popleft()
        if (r, c) == (rows - 1, cols - 1):
            return steps
        if charge == 0:
            continue
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if nr < 0 or nr >= rows or nc < 0 or nc >= cols or grid[nr][nc] == 1:
                continue
            if (nr, nc) in seen:
                continue
            seen.add((nr, nc))
            landed = charge - 1
            if grid[nr][nc] == 2 and spare > 0:
                queue.append((nr, nc, battery, spare - 1, steps + 1))
            else:
                queue.append((nr, nc, landed, spare, steps + 1))
    return -1
