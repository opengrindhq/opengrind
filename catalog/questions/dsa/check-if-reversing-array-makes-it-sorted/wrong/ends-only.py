def can_reverse_sort(nums: list[int]) -> bool:
    # Wrong on purpose: only the first and last values are compared.
    return nums[0] >= nums[-1]
