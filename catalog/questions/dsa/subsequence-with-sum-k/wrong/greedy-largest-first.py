def has_subsequence_with_sum(nums, k):
    # Wrong on purpose: take the largest numbers that still fit, and hope they add up to k.
    total = 0
    for x in sorted(nums, reverse=True):
        if total + x <= k:
            total += x
    return total == k
