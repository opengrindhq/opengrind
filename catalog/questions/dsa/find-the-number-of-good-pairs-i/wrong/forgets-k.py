def number_of_pairs(nums1, nums2, k):
    # Wrong on purpose: the divisor is the nums2 number alone, so k is never used.
    count = 0
    for a in nums1:
        for b in nums2:
            if a % b == 0:
                count += 1
    return count
