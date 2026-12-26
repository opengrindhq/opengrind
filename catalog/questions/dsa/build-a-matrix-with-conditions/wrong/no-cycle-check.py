from collections import deque


def build_matrix(k: int, row_conditions: list[list[int]], col_conditions: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: when an order comes out short, the numbers never taken are added in number order anyway.
    rows = order_of(k, row_conditions)
    cols = order_of(k, col_conditions)
    row_of = {v: i for i, v in enumerate(rows)}
    col_of = {v: i for i, v in enumerate(cols)}
    grid = [[0] * k for _ in range(k)]
    for v in range(1, k + 1):
        row, col = row_of[v], col_of[v]
        grid[row][col] = v
    return grid


def order_of(k: int, conditions: list[list[int]]) -> list[int]:
    after = [[] for _ in range(k + 1)]
    waiting = [0] * (k + 1)
    for first, later in conditions:
        after[first].append(later)
        waiting[later] += 1
    ready = deque(v for v in range(1, k + 1) if waiting[v] == 0)
    order = []
    while ready:
        number = ready.popleft()
        order.append(number)
        for later in after[number]:
            waiting[later] -= 1
            if waiting[later] == 0:
                ready.append(later)
    taken = set(order)
    return order + [v for v in range(1, k + 1) if v not in taken]
