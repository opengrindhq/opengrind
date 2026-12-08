def smallest_range_i(nums: list[int], k: int) -> int:
    # Wrong on purpose: only the largest value moves, so the spread drops by k instead of 2k.
    return max(0, max(nums) - min(nums) - k)
