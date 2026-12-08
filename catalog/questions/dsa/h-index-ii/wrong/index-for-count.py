def h_index(citations: list[int]) -> int:
    # Wrong on purpose: compares the citation count with the position, not with the number of papers left.
    n = len(citations)
    lo, hi = 0, n
    while lo < hi:
        mid = (lo + hi) // 2
        if citations[mid] >= mid:
            hi = mid
        else:
            lo = mid + 1
    return n - lo
