def min_operations(nums1, nums2, k):
    if k == 0:
        return 0 if nums1 == nums2 else -1
    net = positive = 0
    for a, b in zip(nums1, nums2):
        d = a - b
        # Each difference must be a whole number of steps of k.
        if d % k:
            return -1
        net += d
        if d > 0:
            positive += d
    # A move keeps the total fixed, so the differences must cancel out.
    return positive // k if net == 0 else -1
