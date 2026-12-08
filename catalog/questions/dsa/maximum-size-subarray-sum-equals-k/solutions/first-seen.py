def longest_subarray_with_sum(nums, k):
    first_seen = {0: -1}
    total = 0
    best = 0
    for i, value in enumerate(nums):
        total += value
        if total - k in first_seen:
            best = max(best, i - first_seen[total - k])
        first_seen.setdefault(total, i)
    return best
