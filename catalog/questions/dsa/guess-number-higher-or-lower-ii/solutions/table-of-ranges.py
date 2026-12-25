def get_money_amount(n: int) -> int:
    # best[lo][hi] is the least money needed when the number is somewhere from lo to hi.
    # Empty ranges (hi < lo) are never written, so they stay at zero.
    best = [[0] * (n + 2) for _ in range(n + 2)]
    for length in range(2, n + 1):
        for lo in range(1, n - length + 2):
            hi = lo + length - 1
            cheapest = None
            for x in range(lo, hi + 1):
                below = best[lo][x - 1]
                above = best[x + 1][hi]
                worst = x + max(below, above)
                if cheapest is None or worst < cheapest:
                    cheapest = worst
            best[lo][hi] = cheapest
    return best[1][n]
