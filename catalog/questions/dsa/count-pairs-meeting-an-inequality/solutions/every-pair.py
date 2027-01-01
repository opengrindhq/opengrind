def number_of_pairs(nums1, nums2, diff):
    count = 0
    for i in range(len(nums1)):
        earlier = nums1[i] - nums2[i]
        for j in range(i + 1, len(nums1)):
            later = nums1[j] - nums2[j]
            result = earlier - later
            if result <= diff:
                count += 1
    return count
