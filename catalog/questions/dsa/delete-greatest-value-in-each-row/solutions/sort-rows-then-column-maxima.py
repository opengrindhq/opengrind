def delete_greatest_value(grid: list[list[int]]) -> int:
    # Each row in ascending order: the last column holds what round 1 takes out, the one before it round 2, and so on.
    rows = [sorted(row) for row in grid]
    total = 0
    for j in range(len(rows[0]) - 1, -1, -1):
        best = 0
        for row in rows:
            best = max(best, row[j])
        total += best
    return total
