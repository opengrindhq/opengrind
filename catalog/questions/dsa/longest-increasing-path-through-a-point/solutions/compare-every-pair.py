def max_path_length(coordinates: list[list[int]], k: int) -> int:
    n = len(coordinates)
    order = sorted(range(n), key=lambda i: coordinates[i][0])
    # before[p]: the most points in a path ending at p, from every point with a smaller x and y.
    before = [1] * n
    for a, p in enumerate(order):
        for q in order[:a]:
            if coordinates[q][0] < coordinates[p][0] and coordinates[q][1] < coordinates[p][1]:
                before[p] = max(before[p], before[q] + 1)
    # after[p]: the most points in a path starting at p, found by the same check in reverse.
    after = [1] * n
    for a in range(n - 1, -1, -1):
        p = order[a]
        for q in order[a + 1:]:
            if coordinates[q][0] > coordinates[p][0] and coordinates[q][1] > coordinates[p][1]:
                after[p] = max(after[p], after[q] + 1)
    return before[k] + after[k] - 1
