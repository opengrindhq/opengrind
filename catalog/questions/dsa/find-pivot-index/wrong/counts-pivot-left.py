def pivot_index(nums: list[int]) -> int:
    # Wrong on purpose: the number at the position is added to the left total before comparing.
    total = sum(nums)
    left = 0
    for i, x in enumerate(nums):
        left += x
        right = total - left
        if left == right:
            return i
    return -1
