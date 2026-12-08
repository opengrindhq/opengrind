def ways_to_split_array(nums):
    total = sum(nums)
    prefix = 0
    count = 0
    for i in range(len(nums) - 1):
        prefix += nums[i]
        if 2 * prefix >= total:
            count += 1
    return count
