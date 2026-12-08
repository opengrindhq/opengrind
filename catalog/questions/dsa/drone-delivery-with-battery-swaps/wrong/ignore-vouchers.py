from collections import deque


def min_moves(grid: list[list[int]], depot: list[int], customer: list[int], battery: int, vouchers: int) -> int:
    # Wrong on purpose: spare vouchers are never spent, so a dead battery is final.
    rows, cols = len(grid), len(grid[0])
    start = (depot[0], depot[1], battery)
    seen = {start}
    queue = deque([(start, 0)])
    while queue:
        (r, c, b), d = queue.popleft()
        if (r, c) == (customer[0], customer[1]):
            return d
        if b == 0:
            continue
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and grid[nr][nc] != 1:
                nb = battery if grid[nr][nc] == 2 else b - 1
                if (nr, nc, nb) not in seen:
                    seen.add((nr, nc, nb))
                    queue.append(((nr, nc, nb), d + 1))
    return -1
