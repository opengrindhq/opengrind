from collections import deque


def build_matrix(k: int, row_conditions: list[list[int]], col_conditions: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the column order is taken to be the row order.
    below_of = [[] for _ in range(k + 1)]
    waiting = [0] * (k + 1)
    for above, below in row_conditions:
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
    if len(order) < k:
        return []
    grid = [[0] * k for _ in range(k)]
    for i, v in enumerate(order):
        grid[i][i] = v
    return grid
