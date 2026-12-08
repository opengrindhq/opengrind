def max_spending(values: list[list[int]]) -> int:
    # Wrong on purpose: finishes one shop before starting the next.
    total = 0
    day = 0
    for row in values:
        for v in reversed(row):
            day += 1
            total += v * day
    return total
