def max_points(points: list[list[int]]) -> int:
    # Wrong on purpose: commits to the best cell of the first row, then picks greedily row by row.
    prev = max(range(len(points[0])), key=lambda c: points[0][c])
    total = points[0][prev]
    for row in points[1:]:
        prev_col = prev
        prev = max(range(len(row)), key=lambda c: row[c] - abs(c - prev_col))
        total += row[prev] - abs(prev - prev_col)
    return total
