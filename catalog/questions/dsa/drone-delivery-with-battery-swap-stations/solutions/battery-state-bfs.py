from collections import deque


def fewest_moves(grid: list[list[int]], battery: int, vouchers: int) -> int:
    rows, cols = len(grid), len(grid[0])
    start = (0, 0, battery, vouchers)
    seen = {start}
    queue = deque([(start, 0)])
    while queue:
        (r, c, charge, spare), steps = queue.popleft()
        if (r, c) == (rows - 1, cols - 1):
            return steps
        if charge == 0:
            continue
        for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            nr, nc = r + dr, c + dc
            if nr < 0 or nr >= rows or nc < 0 or nc >= cols or grid[nr][nc] == 1:
                continue
            options = [(charge - 1, spare)]
            if grid[nr][nc] == 2 and spare > 0:
                options.append((battery, spare - 1))
            for next_charge, next_spare in options:
                state = (nr, nc, next_charge, next_spare)
                if state not in seen:
                    seen.add(state)
                    queue.append((state, steps + 1))
    return -1
