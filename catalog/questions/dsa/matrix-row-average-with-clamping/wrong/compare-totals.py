def fittest_rows(oxygen: list[list[int]]) -> list[int]:
    # Wrong on purpose: rows are compared by total, before any rounding.
    best = -1
    rows = []
    for i, row in enumerate(oxygen):
        total = sum(v for v in row if 1 <= v <= 100)
        if total > best:
            best = total
            rows = [i]
        elif total == best:
            rows.append(i)
    return rows if (best + 1) // 3 >= 70 else []
