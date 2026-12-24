def mincost_tickets(days: list[int], costs: list[int]) -> int:
    travel = set(days)
    last = days[-1]
    best = [0] * (last + 1)
    for day in range(1, last + 1):
        if day not in travel:
            best[day] = best[day - 1]
            continue
        # A pass that ends today leaves only the days before it to pay for. Before day 1 there is nothing to pay.
        before_day = day - 1
        before_week = max(0, day - 7)
        before_month = max(0, day - 30)
        with_day = best[before_day] + costs[0]
        with_week = best[before_week] + costs[1]
        with_month = best[before_month] + costs[2]
        cheapest = min(with_day, with_week, with_month)
        best[day] = cheapest
    return best[last]
