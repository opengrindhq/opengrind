def contains_nearby_almost_duplicate(nums: list[int], index_diff: int, value_diff: int) -> bool:
    width = value_diff + 1
    buckets = {}
    for i, x in enumerate(nums):
        b = x // width
        if b in buckets:
            return True
        if b - 1 in buckets and x - buckets[b - 1] <= value_diff:
            return True
        if b + 1 in buckets and buckets[b + 1] - x <= value_diff:
            return True
        buckets[b] = x
        if i >= index_diff:
            del buckets[nums[i - index_diff] // width]
    return False
