def fittest_rows(oxygen: list[list[int]]) -> list[int]:
    # Wrong on purpose: a bad reading is left out, so the row is divided by fewer than three.
    best = -1
    rows = []
    for i, row in enumerate(oxygen):
        good = [v for v in row if 1 <= v <= 100]
        avg = int(sum(good) / len(good) + 0.5) if good else 0
        if avg > best:
            best = avg
            rows = [i]
        elif avg == best:
            rows.append(i)
    return rows if best >= 70 else []
