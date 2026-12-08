def longest_subarray_with_sum(nums, k):
    last_seen = {0: -1}
    total = 0
    best = 0
    for i, value in enumerate(nums):
        total += value
        if total - k in last_seen:
            best = max(best, i - last_seen[total - k])
        last_seen[total] = i
    return best
