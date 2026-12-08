def h_index(citations: list[int]) -> int:
    # Wrong on purpose: asks for more citations than the paper count, not at least that many.
    n = len(citations)
    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi) // 2
        if citations[mid] > n - mid:
            hi = mid
        else:
            lo = mid + 1
    return n - lo
