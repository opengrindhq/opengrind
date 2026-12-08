def find_value_of_partition(nums):
    best = None
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            gap = abs(nums[i] - nums[j])
            if best is None or gap < best:
                best = gap
    return best
