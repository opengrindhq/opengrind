def length_of_longest_subsequence(nums, target):
    n = len(nums)
    best = -1
    # Each bit of mask says whether the matching position is picked.
    for mask in range(1 << n):
        total = 0
        picks = []
        for i in range(n):
            if mask >> i & 1:
                total += nums[i]
                picks.append(i)
        count = len(picks)
        if total == target and count > best:
            best = count
    return best
