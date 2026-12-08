def maximum_wealth(accounts):
    best = 0
    for row in accounts:
        best = max(best, sum(row))
    return best
