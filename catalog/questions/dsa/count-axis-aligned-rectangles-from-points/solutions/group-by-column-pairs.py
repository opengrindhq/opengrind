def count_rectangles(points: list[list[int]]) -> int:
    columns: dict[int, list[int]] = {}
    for x, y in points:
        columns.setdefault(x, []).append(y)
    # How many columns have a point at both heights, for each pair (low, high).
    pair_counts: dict[tuple[int, int], int] = {}
    for x, ys in columns.items():
        ys.sort()
        for i in range(len(ys)):
            for j in range(i + 1, len(ys)):
                low, high = ys[i], ys[j]
                sides = pair_counts.get((low, high), 0) + 1
                pair_counts[(low, high)] = sides
    total = 0
    for (bottom, top), shared in pair_counts.items():
        # Any two of the columns that share these heights make a rectangle.
        rectangles = shared * (shared - 1) // 2
        total += rectangles
    return total
