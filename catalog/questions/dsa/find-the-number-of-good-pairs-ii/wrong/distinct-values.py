def number_of_pairs(nums1, nums2, k):
    # Wrong on purpose: a value that appears more than once in nums1 is counted once.
    distinct = set(nums1)
    total = 0
    for a in distinct:
        for b in nums2:
            if a % (b * k) == 0:
                total += 1
    return total
