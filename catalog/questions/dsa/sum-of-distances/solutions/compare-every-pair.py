def distance(nums):
    return [
        sum(abs(i - j) for j in range(len(nums)) if j != i and nums[j] == nums[i])
        for i in range(len(nums))
    ]
