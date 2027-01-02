def longest_within_limit(values: list[int], limit: int) -> int:
    n = len(values)
    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi + 1) // 2
        # What each position costs when mid of them are chosen.
        costs = [mid * (i + 1) + values[i] for i in range(n)]
        cheapest = sorted(costs)[:mid]
        total = sum(cheapest)
        if total <= limit:
            lo = mid
        else:
            hi = mid - 1
    return lo
