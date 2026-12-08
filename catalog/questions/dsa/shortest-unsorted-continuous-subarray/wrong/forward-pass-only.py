def find_unsorted_subarray(nums: list[int]) -> int:
    # Wrong on purpose: both ends are found in one scan from the left.
    biggest = nums[0]
    left = -1
    right = -1
    for i, x in enumerate(nums):
        if x < biggest:
            if left < 0:
                left = i
            right = i
        biggest = max(biggest, x)
    if left < 0:
        return 0
    return right - left + 1
