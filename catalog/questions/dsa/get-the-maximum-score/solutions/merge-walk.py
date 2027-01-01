def max_sum(nums1, nums2):
    i = j = 0
    a = b = 0  # the best total of a path now on nums1, and on nums2
    while i < len(nums1) or j < len(nums2):
        if j >= len(nums2) or (i < len(nums1) and nums1[i] < nums2[j]):
            value = nums1[i]
            a += value
            i += 1
        elif i >= len(nums1) or nums2[j] < nums1[i]:
            value = nums2[j]
            b += value
            j += 1
        else:
            value = nums1[i]
            kept = max(a, b)  # either list can be reached from here, so only the larger total matters
            a = b = kept + value
            i += 1
            j += 1
    return max(a, b) % 1000000007
