def find_indices(nums, index_difference, value_difference):
    # Wrong on purpose: tests the value at j only against the smallest allowed value so far.
    low = -1
    for j in range(index_difference, len(nums)):
        i = j - index_difference
        if low < 0 or nums[i] < nums[low]:
            low = i
        if abs(nums[j] - nums[low]) >= value_difference:
            return [low, j]
    return [-1, -1]
