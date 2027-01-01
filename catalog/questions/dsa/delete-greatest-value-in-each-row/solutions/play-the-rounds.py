def delete_greatest_value(grid: list[list[int]]) -> int:
    # A value taken out becomes 0, which is smaller than every real value.
    rows = [list(row) for row in grid]
    total = 0
    for turn in range(1, len(rows[0]) + 1):
        taken = []
        spots = []
        for row in rows:
            spot = row.index(max(row))
            taken.append(row[spot])
            spots.append(spot)
            row[spot] = 0
        best = max(taken)
        total += best
    return total
