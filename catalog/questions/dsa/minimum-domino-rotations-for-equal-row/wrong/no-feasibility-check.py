def min_domino_rotations(tops, bottoms):
    # Wrong on purpose: counts turns for each candidate without checking that every domino can show it.
    best = -1
    for x in (tops[0], bottoms[0]):
        cost = min(sum(t != x for t in tops), sum(b != x for b in bottoms))
        if best == -1 or cost < best:
            best = cost
    return best
