def mincost_tickets(days: list[int], costs: list[int]) -> int:
    travel = set(days)
    last = days[-1]
    best = [0] * (last + 1)
    for day in range(1, last + 1):
        if day not in travel:
            best[day] = best[day - 1]
            continue
        best[day] = min(
            best[day - 1] + costs[0],
            best[max(0, day - 7)] + costs[1],
            best[max(0, day - 30)] + costs[2],
        )
    return best[last]
