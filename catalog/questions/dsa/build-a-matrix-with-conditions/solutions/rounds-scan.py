def build_matrix(k: int, row_conditions: list[list[int]], col_conditions: list[list[int]]) -> list[list[int]]:
    rows = order_of(k, row_conditions)
    cols = order_of(k, col_conditions)
    if rows is None or cols is None:
        return []
    row_of = {v: i for i, v in enumerate(rows)}
    col_of = {v: i for i, v in enumerate(cols)}
    grid = [[0] * k for _ in range(k)]
    for v in range(1, k + 1):
        row, col = row_of[v], col_of[v]
        grid[row][col] = v
    return grid


def order_of(k: int, conditions: list[list[int]]) -> list[int] | None:
    taken = [False] * (k + 1)
    order = []
    for _ in range(k):
        # Read every rule again: a number waits while one that must come before it is not taken.
        waits = [False] * (k + 1)
        for first, later in conditions:
            if not taken[first]:
                waits[later] = True
        number = next((v for v in range(1, k + 1) if not taken[v] and not waits[v]), None)
        if number is None:
            return None  # every number left waits, so the rules loop
        taken[number] = True
        order.append(number)
    return order
