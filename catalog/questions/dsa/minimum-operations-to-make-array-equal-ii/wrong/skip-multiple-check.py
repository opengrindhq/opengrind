def min_operations(nums1, nums2, k):
    # Wrong on purpose: checks that the totals match, but never that each difference is a multiple of k.
    if k == 0:
        return 0 if nums1 == nums2 else -1
    diffs = [a - b for a, b in zip(nums1, nums2)]
    if sum(diffs) != 0:
        return -1
    return sum(d for d in diffs if d > 0) // k
