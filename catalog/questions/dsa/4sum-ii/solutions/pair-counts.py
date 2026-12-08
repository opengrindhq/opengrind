def four_sum_count(nums1, nums2, nums3, nums4):
    counts = {}
    for a in nums1:
        for b in nums2:
            s = a + b
            counts[s] = counts.get(s, 0) + 1
    total = 0
    for c in nums3:
        for d in nums4:
            total += counts.get(-(c + d), 0)
    return total
