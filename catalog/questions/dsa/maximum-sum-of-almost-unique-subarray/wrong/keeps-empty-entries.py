def max_sum(nums, m, k):
    counts = {}
    total = 0
    best = 0
    for i in range(len(nums)):
        joining = nums[i]
        counts[joining] = counts.get(joining, 0) + 1
        total += joining
        if i >= k:
            old = i - k
            leaving = nums[old]
            total -= leaving
            # Wrong on purpose: an entry that reaches 0 stays, so a value that has left still counts.
            counts[leaving] -= 1
        if i >= k - 1:
            distinct = len(counts)
            if distinct >= m:
                best = max(best, total)
    return best
