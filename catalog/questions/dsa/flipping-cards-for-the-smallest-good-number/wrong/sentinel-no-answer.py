def smallest_good_number(fronts, backs):
    stuck = {f for f, b in zip(fronts, backs) if f == b}
    best = 2001
    for f, b in zip(fronts, backs):
        for v in (f, b):
            if v not in stuck:
                best = min(best, v)
    return best
