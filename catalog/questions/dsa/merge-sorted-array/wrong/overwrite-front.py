def merge(nums1, m, nums2, n):
    # Wrong on purpose: fills from the front, so slots that still hold unread values get overwritten.
    i = j = 0
    for k in range(m + n):
        if j >= n or (i < m and nums1[i] <= nums2[j]):
            nums1[k] = nums1[i]
            i += 1
        else:
            nums1[k] = nums2[j]
            j += 1
