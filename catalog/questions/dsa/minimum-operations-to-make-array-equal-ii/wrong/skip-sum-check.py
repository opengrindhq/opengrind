def min_operations(nums1, nums2, k):
    # Wrong on purpose: checks the multiples of k, but never checks that the totals match.
    if k == 0:
        return 0 if nums1 == nums2 else -1
    diffs = [a - b for a, b in zip(nums1, nums2)]
    if any(d % k for d in diffs):
        return -1
    return sum(d for d in diffs if d > 0) // k
