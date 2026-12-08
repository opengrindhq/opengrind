def smallest_range_i(nums: list[int], k: int) -> int:
    # Wrong on purpose: the answer is returned even when it is negative.
    return max(nums) - min(nums) - 2 * k
