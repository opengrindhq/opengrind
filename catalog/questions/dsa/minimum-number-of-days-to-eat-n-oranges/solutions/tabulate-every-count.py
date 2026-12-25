def min_days(n: int) -> int:
    # best[pile] is the fewest days for a pile of that size, filled in from the smallest pile up.
    best = [0] * (n + 1)
    for pile in range(1, n + 1):
        half = pile // 2
        third = pile // 3
        extra_half = pile % 2    # 0 when the pile can be halved
        extra_third = pile % 3   # 0 when two thirds of the pile can be eaten
        fewest = best[pile - 1] + 1
        if extra_half == 0:
            fewest = min(fewest, best[half] + 1)
        if extra_third == 0:
            fewest = min(fewest, best[third] + 1)
        best[pile] = fewest
    return best[n]
