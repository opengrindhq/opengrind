def maximum_difference(nums: list[int]) -> int:
    min_val = nums[0]
    best = -1
    for j in range(1, len(nums)):
        if nums[j] > min_val:
            difference = nums[j] - min_val  # the best pair that ends at j
            best = max(best, difference)
        else:
            min_val = nums[j]
    return best
