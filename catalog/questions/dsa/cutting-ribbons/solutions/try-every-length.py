def max_length(ribbons: list[int], k: int) -> int:
    # Try every length from the longest ribbon down, and stop at the first one that gives k pieces.
    for x in range(max(ribbons), 0, -1):
        if sum(r // x for r in ribbons) >= k:
            return x
    return 0
