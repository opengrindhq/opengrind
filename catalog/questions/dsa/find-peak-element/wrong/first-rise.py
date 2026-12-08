def find_peak_element(nums: list[int]) -> int:
    # Wrong on purpose: return the first element that beats the one before it, without looking right.
    for i in range(1, len(nums)):
        if nums[i] > nums[i - 1]:
            return i
    return 0
