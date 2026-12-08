def reverse_array(nums: list[int]) -> list[int]:
    # Wrong on purpose: one swap step too many, so on an even-length list the last step undoes the middle pair.
    n = len(nums)
    for i in range(n // 2 + 1):
        j = n - 1 - i
        nums[i], nums[j] = nums[j], nums[i]
    return nums
