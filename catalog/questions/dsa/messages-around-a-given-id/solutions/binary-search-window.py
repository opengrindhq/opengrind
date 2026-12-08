def messages_around(ids: list[int], target: int) -> list[int]:
    lo, hi = 0, len(ids)
    while lo < hi:
        mid = (lo + hi) // 2
        if ids[mid] < target:
            lo = mid + 1
        else:
            hi = mid
    spot = lo
    end = spot + 5
    if spot < len(ids) and ids[spot] == target:
        end = spot + 6
    start = max(0, spot - 5)
    return ids[start:end]
