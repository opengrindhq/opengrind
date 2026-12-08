def max_score(nums, x):
    # best[j] is the highest score of a walk that ends at position j.
    best = [nums[0]] + [0] * (len(nums) - 1)
    for j in range(1, len(nums)):
        best[j] = nums[j] + max(
            best[i] - (x if (nums[i] - nums[j]) % 2 else 0) for i in range(j)
        )
    return max(best)
