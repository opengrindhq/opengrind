def find_value_of_partition(nums):
    best = None
    for i in range(len(nums) - 1):
        for j in range(i + 1, len(nums)):
            low = min(nums[i], nums[j])
            high = max(nums[i], nums[j])
            gap = high - low
            if best is None or gap < best:
                best = gap
    return best
