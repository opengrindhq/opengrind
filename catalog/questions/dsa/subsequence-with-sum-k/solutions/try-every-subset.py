def has_subsequence_with_sum(nums, k):
    n = len(nums)
    for mask in range(1 << n):
        # Each bit of mask says whether that number is in the group.
        total = 0
        for i in range(n):
            if mask >> i & 1:
                total += nums[i]
        if total == k:
            return True
    return False
