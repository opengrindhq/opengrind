def pivot_index(nums: list[int]) -> int:
    total = sum(nums)
    left = 0
    for i, x in enumerate(nums):
        # The right side is the whole total without the left side and this number.
        if left == total - left - x:
            return i
        left += x
    return -1
