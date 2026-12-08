def longest_subarray(nums: list[int]) -> int:
    # Wrong on purpose: an off-by-one lets the window hold two zeros, and removing one of them is not enough.
    left = 0
    zeros = 0
    best = 0
    for right, value in enumerate(nums):
        if value == 0:
            zeros += 1
        while zeros > 2:
            if nums[left] == 0:
                zeros -= 1
            left += 1
        best = max(best, right - left + 1)
    return best - 1
