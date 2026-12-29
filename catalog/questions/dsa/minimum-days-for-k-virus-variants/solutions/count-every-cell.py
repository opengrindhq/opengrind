def min_days(points: list[list[int]], k: int) -> int:
    # The best cell is never outside the smallest box that holds every start.
    left, right = min(x for x, y in points), max(x for x, y in points)
    bottom, top = min(y for x, y in points), max(y for x, y in points)

    days, best = -1, 0
    while best < k:
        days += 1
        held = []  # held[y - bottom][x - left] is how many variants cell (x, y) holds on this day
        for y in range(bottom, top + 1):
            row = [sum(1 for a, b in points if abs(x - a) + abs(y - b) <= days) for x in range(left, right + 1)]
            held.append(row)
            best = max(best, max(row))
    return days
