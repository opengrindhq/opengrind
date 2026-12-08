def min_domino_rotations(tops, bottoms):
    best = -1
    for x in {tops[0], bottoms[0]}:
        if any(t != x and b != x for t, b in zip(tops, bottoms)):
            continue
        # Dominoes whose top is not x must be turned to bring x up, and the same for the bottom row.
        cost = min(sum(t != x for t in tops), sum(b != x for b in bottoms))
        if best == -1 or cost < best:
            best = cost
    return best
