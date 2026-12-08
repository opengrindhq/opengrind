def largest_balanced_sum(nums):
    best_ending_at = []
    for i, v in enumerate(nums):
        before = 0
        for j in range(i):
            if nums[i] - nums[j] >= i - j and best_ending_at[j] > before:
                before = best_ending_at[j]
        best_ending_at.append(v + before)
    return max(best_ending_at)
