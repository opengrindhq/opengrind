def maximal_network_rank(n, roads):
    best = 0
    for x in range(n):
        for y in range(x + 1, n):
            pair = (x, y)
            # Read the whole road list again. A road that touches both cities is still one road.
            rank = sum(1 for a, b in roads if a in pair or b in pair)
            best = max(best, rank)
    return best
