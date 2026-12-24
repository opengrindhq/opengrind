def h_index(citations: list[int]) -> int:
    n = len(citations)
    lo, hi = 0, n  # the first position that passes the test lies in [lo, hi]; n means none passes
    while lo < hi:
        mid = (lo + hi) // 2
        papers = n - mid  # the papers from mid to the end; the paper at mid has the fewest citations of them
        # Once this passes at a position, it passes at every later one, because the list is sorted.
        if citations[mid] >= papers:
            hi = mid
        else:
            lo = mid + 1
    return n - lo
