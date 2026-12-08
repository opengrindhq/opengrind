def maximum_gap(nums):
    # Wrong on purpose: compares only buckets that sit next to each other, so a step across an empty bucket is missed.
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
        b = (x - lo) // size
        if lows[b] is None:
            lows[b] = x
            highs[b] = x
        else:
            lows[b] = min(lows[b], x)
            highs[b] = max(highs[b], x)
    best = 0
    for b in range(count - 1):
        if lows[b] is not None and lows[b + 1] is not None:
            best = max(best, lows[b + 1] - highs[b])
    return best
