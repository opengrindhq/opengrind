def max_taxi_earnings(n: int, rides: list[list[int]]) -> int:
    # by_end[p] holds (pickup point, profit) for every ride that gets off at point p.
    by_end = [[] for _ in range(n + 1)]
    for start, end, tip in rides:
        by_end[end].append((start, end - start + tip))
    best = [0] * (n + 1)  # best[p]: the most money by point p; best[0] is a spare 0
    for point in range(1, n + 1):
        kept = best[point - 1]  # nobody gets off here
        best[point] = kept
        for start, profit in by_end[point]:
            total = best[start] + profit  # this ride is the last one
            best[point] = max(best[point], total)
    return best[n]
