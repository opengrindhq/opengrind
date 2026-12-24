def contains_nearby_almost_duplicate(nums: list[int], index_diff: int, value_diff: int) -> bool:
    for i in range(len(nums)):
        for j in range(max(0, i - index_diff), i):
            gap = abs(nums[i] - nums[j])
            if gap <= value_diff:
                return True
    return False
