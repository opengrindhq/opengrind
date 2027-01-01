def smallest_good_number(fronts, backs):
    n = len(fronts)
    # A number printed on both sides of one card faces up whatever we do, so it can never be good.
    stuck = set()
    for i in range(n):
        if fronts[i] == backs[i]:
            stuck.add(fronts[i])

    best = 0
    for i in range(n):
        for v in (fronts[i], backs[i]):
            if v not in stuck and (best == 0 or v < best):
                best = v
    return best
