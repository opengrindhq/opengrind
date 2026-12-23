def find_peak_element(nums: list[int]) -> int:
    for i in range(len(nums) - 1):
        value, after = nums[i], nums[i + 1]
        if value > after:  # the walk climbed to here, so the value before is smaller too
            return i
    return len(nums) - 1  # never dropped: the last value is the peak
