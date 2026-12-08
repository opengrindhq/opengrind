def maximal_network_rank(n, roads):
    best = 0
    for x in range(n):
        for y in range(x + 1, n):
            # Count the roads that touch x or y by scanning the whole road list.
            rank = sum(1 for a, b in roads if a in (x, y) or b in (x, y))
            best = max(best, rank)
    return best
