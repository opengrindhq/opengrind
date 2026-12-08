def find_in_mountain_array(target, mountain_arr):
    n = mountain_arr.length()
    # Find the highest value: the first index whose next value is smaller.
    lo, hi = 0, n - 1
    while lo < hi:
        mid = (lo + hi) // 2
        if mountain_arr.get(mid) < mountain_arr.get(mid + 1):
            lo = mid + 1
        else:
            hi = mid
    peak = lo
    # The rising side is sorted, and its indices are the smaller ones, so search it first.
    lo, hi = 0, peak
    while lo <= hi:
        mid = (lo + hi) // 2
        value = mountain_arr.get(mid)
        if value == target:
            return mid
        if value < target:
            lo = mid + 1
        else:
            hi = mid - 1
    # The falling side is sorted the other way round.
    lo, hi = peak + 1, n - 1
    while lo <= hi:
        mid = (lo + hi) // 2
        value = mountain_arr.get(mid)
        if value == target:
            return mid
        if value > target:
            lo = mid + 1
        else:
            hi = mid - 1
    return -1
