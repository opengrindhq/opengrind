def pivot_index(nums: list[int]) -> int:
    total = sum(nums)
    left = 0
    for i, x in enumerate(nums):
        # The right side is the whole total without the left side and this number.
        right = total - left - x
        if left == right:
            return i
        left += x
    return -1
