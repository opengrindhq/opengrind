def min_stabs(n: int) -> int:
    best = [0] * (n + 1)  # best[h]: fewest stabs from health h to 0
    for h in range(1, n + 1):
        here = best[h - 1] + 1
        d = 2
        while d * d <= h:  # d is the smaller factor, so h // d is the larger
            if h % d == 0:
                larger = h // d
                here = min(here, best[larger] + 1)
            d += 1
        best[h] = here
    return best[n]
