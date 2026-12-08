def build_matrix(k: int, row_conditions: list[list[int]], col_conditions: list[list[int]]) -> list[list[int]]:
    rows = scan_order(k, row_conditions)
    cols = scan_order(k, col_conditions)
    if rows is None or cols is None:
        return []
    row_of = {v: i for i, v in enumerate(rows)}
    col_of = {v: i for i, v in enumerate(cols)}
    grid = [[0] * k for _ in range(k)]
    for v in range(1, k + 1):
        grid[row_of[v]][col_of[v]] = v
    return grid


def scan_order(k: int, conditions: list[list[int]]) -> list[int] | None:
    # Each round rescans every rule, then takes the smallest number that nothing unplaced must sit above.
    placed = [False] * (k + 1)
    order = []
    for _ in range(k):
        blocked = [False] * (k + 1)
        for above, below in conditions:
            if not placed[above]:
                blocked[below] = True
        pick = next((v for v in range(1, k + 1) if not placed[v] and not blocked[v]), None)
        if pick is None:
            return None
        placed[pick] = True
        order.append(pick)
    return order
