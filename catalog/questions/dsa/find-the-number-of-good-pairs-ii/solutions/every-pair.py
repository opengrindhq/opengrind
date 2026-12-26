def number_of_pairs(nums1, nums2, k):
    total = 0
    for a in nums1:
        for b in nums2:
            # t is the target: the number that has to divide a.
            t = b * k
            if a % t == 0:
                total += 1
    return total
