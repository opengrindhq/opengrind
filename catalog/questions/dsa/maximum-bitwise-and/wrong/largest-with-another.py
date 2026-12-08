def maximum_bitwise_and(nums):
    # Wrong on purpose: assumes the best pair always includes the largest number.
    top = max(range(len(nums)), key=lambda i: nums[i])
    return max(nums[top] & nums[j] for j in range(len(nums)) if j != top)
