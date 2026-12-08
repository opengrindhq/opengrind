def find_minimum(nums: list[int]) -> int:
    # Wrong on purpose: the loop stops one value early, so the last value is never compared.
    low = nums[0]
    for i in range(1, len(nums) - 1):
        if nums[i] < low:
            low = nums[i]
    return low
