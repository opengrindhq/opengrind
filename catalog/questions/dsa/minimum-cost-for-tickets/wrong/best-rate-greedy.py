def mincost_tickets(days: list[int], costs: list[int]) -> int:
    # Wrong on purpose: at each uncovered travel day, buys the pass with the lowest price per travel day it
    # would cover, and never looks at what the choice does to later days.
    lengths = [1, 7, 30]
    total = 0
    i = 0
    while i < len(days):
        start = days[i]
        best = None
        for cost, length in zip(costs, lengths):
            covered = sum(1 for d in days if start <= d < start + length)
            rate = cost / covered
            if best is None or rate < best[0]:
                best = (rate, cost, length)
        total += best[1]
        while i < len(days) and days[i] < start + best[2]:
            i += 1
    return total
