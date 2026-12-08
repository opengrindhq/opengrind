def find_indices(nums, index_difference, value_difference):
    low = high = -1  # positions of the smallest and largest value among the allowed earlier positions
    for j in range(index_difference, len(nums)):
        i = j - index_difference  # the earlier position that just became allowed
        if low < 0 or nums[i] < nums[low]:
            low = i
        if high < 0 or nums[i] > nums[high]:
            high = i
        if abs(nums[j] - nums[low]) >= value_difference:
            return [low, j]
        if abs(nums[j] - nums[high]) >= value_difference:
            return [high, j]
    return [-1, -1]
