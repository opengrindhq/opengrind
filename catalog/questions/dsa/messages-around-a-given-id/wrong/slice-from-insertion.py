def messages_around(ids: list[int], target: int) -> list[int]:
    # Wrong on purpose: five ids after the insertion spot, even when target itself sits there.
    lo, hi = 0, len(ids)
    while lo < hi:
        mid = (lo + hi) // 2
        if ids[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    start = max(0, lo - 5)
    return ids[start:lo + 5]
