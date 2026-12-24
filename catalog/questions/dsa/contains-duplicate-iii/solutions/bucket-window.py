def contains_nearby_almost_duplicate(nums: list[int], index_diff: int, value_diff: int) -> bool:
    width = value_diff + 1
    buckets = {}
    for i, x in enumerate(nums):
        b = x // width
        if b in buckets:
            return True
        below, above = b - 1, b + 1
        if below in buckets:
            kept_below = buckets[below]
            gap_below = x - kept_below
            if gap_below <= value_diff:
                return True
        if above in buckets:
            kept_above = buckets[above]
            gap_above = kept_above - x
            if gap_above <= value_diff:
                return True
        buckets[b] = x
        if i >= index_diff:
            old = nums[i - index_diff]
            old_bucket = old // width
            del buckets[old_bucket]
    return False
