def maximum_sum(nums):
    best = -1
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            if sum(int(d) for d in str(nums[i])) == sum(int(d) for d in str(nums[j])):
                best = max(best, nums[i] + nums[j])
    return best
