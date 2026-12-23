def longest_ones(nums: list[int], k: int) -> int:
    best = 0
    left = 0
    zeros = 0
    for right, value in enumerate(nums):
        if value == 0:
            zeros += 1
        while zeros > k:
            if nums[left] == 0:
                zeros -= 1
            left += 1
        length = right - left + 1
        best = max(best, length)
    return best
