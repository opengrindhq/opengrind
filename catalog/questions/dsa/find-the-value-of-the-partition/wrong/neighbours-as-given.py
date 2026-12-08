def find_value_of_partition(nums):
    return min(abs(nums[i + 1] - nums[i]) for i in range(len(nums) - 1))
