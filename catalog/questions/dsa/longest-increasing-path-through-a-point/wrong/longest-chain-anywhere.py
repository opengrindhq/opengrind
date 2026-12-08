def max_path_length(coordinates: list[list[int]], k: int) -> int:
    n = len(coordinates)
    order = sorted(range(n), key=lambda i: coordinates[i][0])
    best = [1] * n
    for a, p in enumerate(order):
        for q in order[:a]:
            if coordinates[q][0] < coordinates[p][0] and coordinates[q][1] < coordinates[p][1]:
                best[p] = max(best[p], best[q] + 1)
    # Mistake: the longest path anywhere is returned, whether or not it passes through point k.
    return max(best)
