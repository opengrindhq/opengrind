def longest_within_limit(values: list[int], limit: int) -> int:
    # Wrong on purpose: take the k smallest raw values, ignoring what the position adds.
    n = len(values)
    order = sorted(range(n), key=lambda i: values[i])

    def score(k: int) -> int:
        return sum(k * (i + 1) + values[i] for i in order[:k])

    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if score(mid) <= limit:
            lo = mid
        else:
            hi = mid - 1
    return lo
