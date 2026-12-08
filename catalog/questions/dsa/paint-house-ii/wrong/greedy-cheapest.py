def min_paint_cost(costs: list[list[int]]) -> int:
    # Wrong on purpose: each house takes the cheapest color that differs from the house before.
    total, prev = 0, -1
    for row in costs:
        best = min((c for c in range(len(row)) if c != prev), key=lambda c: row[c])
        total += row[best]
        prev = best
    return total
