def max_length(ribbons: list[int], k: int) -> int:
    # Wrong on purpose: counts whole ribbons long enough for x, not the pieces each one can give.
    best = 0
    for x in range(1, max(ribbons) + 1):
        if sum(1 for r in ribbons if r >= x) >= k:
            best = x
    return best
