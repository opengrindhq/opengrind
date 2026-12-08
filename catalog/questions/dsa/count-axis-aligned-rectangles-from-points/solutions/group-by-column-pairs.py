def count_rectangles(points: list[list[int]]) -> int:
    columns: dict[int, list[int]] = {}
    for x, y in points:
        columns.setdefault(x, []).append(y)
    pair_counts: dict[tuple[int, int], int] = {}
    for ys in columns.values():
        ys.sort()
        for i in range(len(ys)):
            for j in range(i + 1, len(ys)):
                key = (ys[i], ys[j])
                pair_counts[key] = pair_counts.get(key, 0) + 1
    total = 0
    for c in pair_counts.values():
        total += c * (c - 1) // 2
    return total
