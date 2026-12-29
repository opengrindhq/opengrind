def min_operations(nums1, nums2, k):
    # Wrong on purpose: checks the multiples of k, but never checks that the totals match.
    if k == 0:
        return 0 if nums1 == nums2 else -1
    positive = 0
    for a, b in zip(nums1, nums2):
        d = a - b
        if d % k:
            return -1
        if d > 0:
            positive += d
    return positive // k
