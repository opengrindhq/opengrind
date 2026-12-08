def number_of_pairs(nums1, nums2, diff):
    # Wrong on purpose: drops the pairs that land exactly on the bound.
    count = 0
    for i in range(len(nums1)):
        for j in range(i + 1, len(nums1)):
            if nums1[i] - nums1[j] < nums2[i] - nums2[j] + diff:
                count += 1
    return count
