def three_sum_closest(nums, target):
    n = len(nums)
    best, best_gap = None, float("inf")
    for i in range(n - 2):
        for j in range(i + 1, n - 1):
            for k in range(j + 1, n):
                total = nums[i] + nums[j] + nums[k]
                gap = abs(total - target)
                if gap < best_gap:
                    best, best_gap = total, gap
    return best
