# Wrong on purpose: each day takes the best activity that differs from yesterday's pick.
def max_points(points: list[list[int]]) -> int:
    total = 0
    prev = -1
    for row in points:
        choice = max((j for j in range(3) if j != prev), key=lambda j: row[j])
        total += row[choice]
        prev = choice
    return total
