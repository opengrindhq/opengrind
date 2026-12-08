def book_allocation(pages: list[int], students: int) -> int:
    # Wrong on purpose: accepts a limit only when it needs strictly fewer students than given.
    if students > len(pages):
        return -1

    def students_needed(limit: int) -> int:
        count = 1
        load = 0
        for p in pages:
            if load + p > limit:
                count += 1
                load = p
            else:
                load += p
        return count

    lo, hi = max(pages), sum(pages)
    while lo < hi:
        mid = lo + (hi - lo) // 2
        if students_needed(mid) < students:
            hi = mid
        else:
            lo = mid + 1
    return lo
