def h_index(citations: list[int]) -> int:
    n = len(citations)
    lo, hi = 0, n  # the first position that passes the test lies in [lo, hi]
    while lo < hi:
        mid = (lo + hi) // 2
        # The papers from mid to the end are n - mid in number, so they all have at least n - mid citations
        # when this passes; the test only flips once, from fail to pass, because the list is sorted.
        if citations[mid] >= n - mid:
            hi = mid
        else:
            lo = mid + 1
    return n - lo
