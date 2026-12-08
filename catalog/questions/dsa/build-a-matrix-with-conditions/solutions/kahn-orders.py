from collections import deque


def build_matrix(k: int, row_conditions: list[list[int]], col_conditions: list[list[int]]) -> list[list[int]]:
    rows = topo_order(k, row_conditions)
    cols = topo_order(k, col_conditions)
    if len(rows) < k or len(cols) < k:
        return []
    row_of = {v: i for i, v in enumerate(rows)}
    col_of = {v: i for i, v in enumerate(cols)}
    grid = [[0] * k for _ in range(k)]
    for v in range(1, k + 1):
        grid[row_of[v]][col_of[v]] = v
    return grid


def topo_order(k: int, conditions: list[list[int]]) -> list[int]:
    # Numbers that nothing must sit above come first; placing one frees the numbers it must sit above.
    below_of = [[] for _ in range(k + 1)]
    waiting = [0] * (k + 1)
    for above, below in conditions:
        below_of[above].append(below)
        waiting[below] += 1
    queue = deque(v for v in range(1, k + 1) if waiting[v] == 0)
    order = []
    while queue:
        v = queue.popleft()
        order.append(v)
        for w in below_of[v]:
            waiting[w] -= 1
            if waiting[w] == 0:
                queue.append(w)
    return order
