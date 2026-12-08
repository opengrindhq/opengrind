def max_subsequence(nums, k):
    first_at = {}
    for i, x in enumerate(nums):
        first_at.setdefault(x, i)
    chosen = sorted(first_at, reverse=True)[:k]
    indices = sorted(first_at[v] for v in chosen)
    return [nums[i] for i in indices]
