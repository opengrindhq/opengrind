def longest_within_limit(values: list[int], limit: int) -> int:
    n = len(values)

    def min_score(k: int) -> int:
        # Score each position would have in a subsequence of length k, cheapest first.
        costs = sorted(k * (i + 1) + values[i] for i in range(n))
        return sum(costs[:k])

    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if min_score(mid) <= limit:
            lo = mid
        else:
            hi = mid - 1
    return lo
