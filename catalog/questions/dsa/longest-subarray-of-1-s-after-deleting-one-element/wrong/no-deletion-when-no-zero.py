def longest_subarray(nums: list[int]) -> int:
    # Wrong on purpose: only subtracts the removed element when the window holds a zero.
    left = 0
    zeros = 0
    best = 0
    for right, value in enumerate(nums):
        if value == 0:
            zeros += 1
        while zeros > 1:
            if nums[left] == 0:
                zeros -= 1
            left += 1
        size = right - left + 1
        best = max(best, size - 1 if zeros == 1 else size)
    return best
