def maximum_sum(nums):
    best = -1
    for i in range(len(nums)):
        for j in range(i + 1, len(nums)):
            left_sum = sum(int(d) for d in str(nums[i]))
            right_sum = sum(int(d) for d in str(nums[j]))
            if left_sum == right_sum:
                total = nums[i] + nums[j]
                best = max(best, total)
    return best
