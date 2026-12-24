def longest_subarray(nums: list[int]) -> int:
    left = 0
    zeros = 0  # zeros inside the window [left, right]
    best = 0
    for right, value in enumerate(nums):
        if value == 0:
            zeros += 1
        while zeros > 1:
            if nums[left] == 0:
                zeros -= 1
            left += 1
        length = right - left + 1
        best = max(best, length)
    # One element must be removed: a zero inside the window, or a 1 when there is none.
    return best - 1
