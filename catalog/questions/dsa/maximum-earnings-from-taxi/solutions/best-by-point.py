def max_taxi_earnings(n: int, rides: list[list[int]]) -> int:
    # by_end[p] holds (pickup point, profit) for every ride that gets off at point p.
    by_end = [[] for _ in range(n + 1)]
    for start, end, tip in rides:
        by_end[end].append((start, end - start + tip))
    best = [0] * (n + 1)
    for point in range(1, n + 1):
        best[point] = best[point - 1]
        for start, profit in by_end[point]:
            best[point] = max(best[point], best[start] + profit)
    return best[n]
