def min_days(n: int) -> int:
    # best[pile] is the fewest days for a pile of that size, filled in from the smallest pile up.
    best = [0] * (n + 1)
    for pile in range(1, n + 1):
        options = [best[pile - 1]]
        if pile % 2 == 0:
            options.append(best[pile // 2])
        if pile % 3 == 0:
            options.append(best[pile // 3])
        best[pile] = 1 + min(options)
    return best[n]
