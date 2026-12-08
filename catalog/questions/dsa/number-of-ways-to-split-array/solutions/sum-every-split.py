def ways_to_split_array(nums):
    count = 0
    for i in range(len(nums) - 1):
        left = sum(nums[: i + 1])
        right = sum(nums[i + 1 :])
        if left >= right:
            count += 1
    return count
