def delete_greatest_value(grid: list[list[int]]) -> int:
    # Each row in ascending order: column j from the right holds the values taken out in round j.
    rows = [sorted(row) for row in grid]
    total = 0
    for j in range(len(rows[0]) - 1, -1, -1):
        total += max(row[j] for row in rows)
    return total
