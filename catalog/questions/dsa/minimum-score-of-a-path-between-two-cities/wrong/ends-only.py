def min_score(n, roads):
    # Wrong on purpose: only the roads that touch city 1 or city n are considered.
    return min(length for a, b, length in roads if 1 in (a, b) or n in (a, b))
