def four_sum_count(nums1, nums2, nums3, nums4):
    sums = {a + b for a in nums1 for b in nums2}
    total = 0
    for c in nums3:
        for d in nums4:
            if -(c + d) in sums:
                total += 1
    return total
