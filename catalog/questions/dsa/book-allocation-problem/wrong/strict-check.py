def book_allocation(pages: list[int], students: int) -> int:
    # Wrong on purpose: accepts a limit only when it needs strictly fewer students than given.
    if students > len(pages):
        return -1

    def students_needed(limit: int) -> int:
        count = 1
        load = 0
        for p in pages:
            grown = load + p
            if grown > limit:
                count += 1
                load = p
            else:
                load = grown
        return count

    total = sum(pages)
    lo, hi = max(pages), total
    while lo < hi:
        mid = lo + (hi - lo) // 2
        needed = students_needed(mid)
        if needed < students:
            hi = mid
        else:
            lo = mid + 1
    return lo
