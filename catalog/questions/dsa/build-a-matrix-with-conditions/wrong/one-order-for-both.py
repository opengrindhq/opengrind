from collections import deque


def build_matrix(k: int, row_conditions: list[list[int]], col_conditions: list[list[int]]) -> list[list[int]]:
    # Wrong on purpose: the row order is used for the columns too, and the column rules are never read.
    after = [[] for _ in range(k + 1)]
    waiting = [0] * (k + 1)
    for first, later in row_conditions:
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
    if len(order) < k:
        return []
    grid = [[0] * k for _ in range(k)]
    for i, number in enumerate(order):
        grid[i][i] = number
    return grid
