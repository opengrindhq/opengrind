def max_vacation_days(flights: list[list[int]], days: list[list[int]]) -> int:
    # Wrong on purpose: each Monday moves to the city with the most vacation days this week, ignoring later weeks.
    n, k = len(days), len(days[0])
    here = 0
    total = 0
    for week in range(k):
        options = [here] + [c for c in range(n) if c != here and flights[here][c] == 1]
        here = max(options, key=lambda c: (days[c][week], -c))
        total += days[here][week]
    return total
