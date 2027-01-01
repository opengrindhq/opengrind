def max_sum(nums1, nums2):
    i = j = 0
    a = b = 0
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
            reach1, reach2 = a, b
            a = reach2 + value
            b = reach1 + value
            i += 1
            j += 1
    return max(a, b) % 1000000007
