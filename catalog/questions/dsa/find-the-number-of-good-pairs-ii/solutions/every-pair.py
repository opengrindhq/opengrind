def number_of_pairs(nums1, nums2, k):
    total = 0
    for a in nums1:
        for b in nums2:
            if a % (b * k) == 0:
                total += 1
    return total
