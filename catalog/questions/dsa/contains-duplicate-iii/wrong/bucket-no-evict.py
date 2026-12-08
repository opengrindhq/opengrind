def contains_nearby_almost_duplicate(nums: list[int], index_diff: int, value_diff: int) -> bool:
    # Wrong on purpose: the buckets are never emptied, so values far back in the list still count.
    width = value_diff + 1
    buckets = {}
    for x in nums:
        b = x // width
        if b in buckets:
            return True
        if b - 1 in buckets and x - buckets[b - 1] <= value_diff:
            return True
        if b + 1 in buckets and buckets[b + 1] - x <= value_diff:
            return True
        buckets[b] = x
    return False
