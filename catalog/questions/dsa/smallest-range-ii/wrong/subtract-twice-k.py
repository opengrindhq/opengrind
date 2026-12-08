def smallest_range_ii(nums: list[int], k: int) -> int:
    # Wrong on purpose: assumes the spread shrinks by 2k and never goes below zero.
    return max(0, max(nums) - min(nums) - 2 * k)
