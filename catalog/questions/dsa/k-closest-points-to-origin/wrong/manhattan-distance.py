def k_closest(points, k):
    # Wrong on purpose: ranks by the Manhattan distance, |x| + |y|, not the straight-line distance.
    return sorted(points, key=lambda p: abs(p[0]) + abs(p[1]))[:k]
