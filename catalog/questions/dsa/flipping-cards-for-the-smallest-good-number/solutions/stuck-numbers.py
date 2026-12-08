def smallest_good_number(fronts, backs):
    # A number printed on both sides of one card faces up whatever we do, so it can never be good.
    stuck = {f for f, b in zip(fronts, backs) if f == b}
    best = 0
    for f, b in zip(fronts, backs):
        for v in (f, b):
            if v not in stuck and (best == 0 or v < best):
                best = v
    return best
