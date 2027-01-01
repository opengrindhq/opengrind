def smallest_good_number(fronts, backs):
    n = len(fronts)
    best = 0
    for i in range(n):
        for v in (fronts[i], backs[i]):
            # Lay every card that has v with v face down, and read what faces up.
            up = [backs[k] if fronts[k] == v else fronts[k] for k in range(n)]
            if v not in up and (best == 0 or v < best):
                best = v
    return best
