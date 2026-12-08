def number_of_pairs(nums1, nums2, k):
    # Wrong on purpose: k is never multiplied into the divisor.
    total = 0
    for a in nums1:
        for b in nums2:
            if a % b == 0:
                total += 1
    return total
