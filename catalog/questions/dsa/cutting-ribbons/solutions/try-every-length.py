def max_length(ribbons: list[int], k: int) -> int:
    # From the longest ribbon down: the first length that gives k pieces is the longest that does.
    for x in range(max(ribbons), 0, -1):
        total = sum(r // x for r in ribbons)
        if total >= k:
            return x
    return 0
