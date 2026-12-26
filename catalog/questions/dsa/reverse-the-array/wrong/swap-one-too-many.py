def reverse_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: the loop runs one pass too long, so on an even-length list the last pass swaps the middle pair back.
    n = len(nums)
    for i in range(n // 2 + 1):
        j = n - 1 - i
        nums[i], nums[j] = nums[j], nums[i]
    return nums
