from collections import deque

STEPS = ((1, 0), (-1, 0), (0, 1), (0, -1))


def min_moves(grid: list[list[int]], depot: list[int], customer: list[int], battery: int, vouchers: int) -> int:
    # Wrong on purpose: a cell is visited once, whatever battery it is reached with.
    rows, cols = len(grid), len(grid[0])
    goal = (customer[0], customer[1])
    first = {(depot[0], depot[1]): battery}  # each visited cell, with the battery left at its first arrival
    queue = deque([(depot[0], depot[1], battery, vouchers, 0)])  # row, column, battery left, vouchers left, moves
    while queue:
        r, c, b, v, d = queue.popleft()
        if (r, c) == goal:
            return d
        if b == 0 and v > 0:
            b, v = battery, v - 1
        if b == 0:
            continue
        moves = [(r + dr, c + dc, battery if grid[r + dr][c + dc] == 2 else b - 1) for dr, dc in STEPS
                 if 0 <= r + dr < rows and 0 <= c + dc < cols and grid[r + dr][c + dc] != 1]
        for nr, nc, nb in moves:
            if (nr, nc) not in first:
                first[nr, nc] = nb
                queue.append((nr, nc, nb, v, d + 1))
    return -1
