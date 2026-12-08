def find_indices(nums, index_difference, value_difference):
    n = len(nums)
    for i in range(n):
        for j in range(n):
            if abs(i - j) >= index_difference and abs(nums[i] - nums[j]) >= value_difference:
                return [i, j]
    return [-1, -1]
