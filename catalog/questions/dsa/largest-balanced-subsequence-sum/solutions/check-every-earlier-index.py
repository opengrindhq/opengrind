def largest_balanced_sum(nums):
    best_ending_at = []
    for i, v in enumerate(nums):
        before = 0
        for j in range(i):
            rise = v - nums[j]
            distance = i - j
            if rise >= distance and best_ending_at[j] > before:
                before = best_ending_at[j]
        best_ending_at.append(v + before)
    return max(best_ending_at)
