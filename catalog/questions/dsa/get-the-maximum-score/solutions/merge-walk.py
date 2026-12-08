def max_sum(nums1, nums2):
    i = j = 0
    a = b = 0
    while i < len(nums1) or j < len(nums2):
        if j >= len(nums2) or (i < len(nums1) and nums1[i] < nums2[j]):
            a += nums1[i]
            i += 1
        elif i >= len(nums1) or nums2[j] < nums1[i]:
            b += nums2[j]
            j += 1
        else:
            best = max(a, b) + nums1[i]
            a = b = best
            i += 1
            j += 1
    return max(a, b) % 1000000007
