def min_domino_rotations(tops, bottoms):
    # Wrong on purpose: only the top half of the first domino is tried as the shared number.
    x = tops[0]
    if any(t != x and b != x for t, b in zip(tops, bottoms)):
        return -1
    return min(sum(t != x for t in tops), sum(b != x for b in bottoms))
