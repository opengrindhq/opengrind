def max_sum(nums, m, k):
    counts = {}  # each value in the window -> how many copies are inside
    total = 0
    best = 0
    for i in range(len(nums)):
        joining = nums[i]
        counts[joining] = counts.get(joining, 0) + 1
        total += joining
        if i >= k:
            old = i - k  # the position that leaves
            leaving = nums[old]
            total -= leaving
            counts[leaving] -= 1
            if counts[leaving] == 0:
                del counts[leaving]  # the last copy left
        if i >= k - 1:
            distinct = len(counts)
            if distinct >= m:
                best = max(best, total)
    return best
