def smallest_range_i(nums: list[int], k: int) -> int:
    # Each end can move inward by k. Every value in between can be moved to fit, and a spread never goes below zero.
    return max(0, max(nums) - min(nums) - 2 * k)
