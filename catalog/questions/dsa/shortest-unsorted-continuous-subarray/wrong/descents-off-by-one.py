def find_unsorted_subarray(nums: list[int]) -> int:
    # Wrong on purpose: the right end is the last descent itself, not the position after it.
    left = -1
    right = -1
    for i in range(len(nums) - 1):
        if nums[i] > nums[i + 1]:
            if left < 0:
                left = i
            right = i
    if left < 0:
        return 0
    return right - left + 1
