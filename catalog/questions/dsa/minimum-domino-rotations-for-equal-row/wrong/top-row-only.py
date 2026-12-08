def min_domino_rotations(tops, bottoms):
    # Wrong on purpose: only counts the turns that make the top row uniform.
    best = -1
    for x in {tops[0], bottoms[0]}:
        if any(t != x and b != x for t, b in zip(tops, bottoms)):
            continue
        cost = sum(t != x for t in tops)
        if best == -1 or cost < best:
            best = cost
    return best
