def fittest_rows(oxygen: list[list[int]]) -> list[int]:
    # Wrong on purpose: the average is cut down to a whole number instead of rounded.
    best = -1
    rows = []
    for i, row in enumerate(oxygen):
        total = sum(v for v in row if 1 <= v <= 100)
        avg = total // 3
        if avg > best:
            best = avg
            rows = [i]
        elif avg == best:
            rows.append(i)
    return rows if best >= 70 else []
