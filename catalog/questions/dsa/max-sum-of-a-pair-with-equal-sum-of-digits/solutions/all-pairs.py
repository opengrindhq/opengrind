def maximum_sum(nums):
    best = -1
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            left_sum = sum(int(d) for d in str(nums[i]))
            right_sum = sum(int(d) for d in str(nums[j]))
            if left_sum == right_sum:
                total = nums[i] + nums[j]
                best = max(best, total)
    return best
