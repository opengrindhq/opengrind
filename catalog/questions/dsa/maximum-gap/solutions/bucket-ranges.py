def maximum_gap(nums):
    n = len(nums)
    if n < 2:
        return 0
    lo, hi = min(nums), max(nums)
    if lo == hi:
        return 0
    size = (hi - lo + n - 2) // (n - 1)
    count = (hi - lo) // size + 1
    lows = [None] * count
    highs = [None] * count
    for x in nums:
        above = x - lo
        b = above // size
        if lows[b] is None:
            lows[b] = x
            highs[b] = x
        else:
            lows[b] = min(lows[b], x)
            highs[b] = max(highs[b], x)
    best = 0
    prev = None
    for i in range(count):
        if lows[i] is None:
            continue
        if prev is not None:
            gap = lows[i] - prev
            best = max(best, gap)
        prev = highs[i]
    return best
