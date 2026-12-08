def fittest_rows(oxygen: list[list[int]]) -> list[int]:
    best = -1
    rows = []
    for i, row in enumerate(oxygen):
        total = sum(v for v in row if 1 <= v <= 100)
        # After clamping every value is 0 to 100, so total is never negative.
        avg = (total + 1) // 3  # nearest whole number to total / 3
        if avg > best:
            best = avg
            rows = [i]
        elif avg == best:
            rows.append(i)
    return rows if best >= 70 else []
