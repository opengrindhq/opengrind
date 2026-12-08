def merge(nums1, m, nums2, n):
    # Wrong on purpose: fills from the back but stops when nums1's real values run out, leaving nums2's rest uncopied.
    i, j, write = m - 1, n - 1, m + n - 1
    while i >= 0 and j >= 0:
        if nums1[i] > nums2[j]:
            nums1[write] = nums1[i]
            i -= 1
        else:
            nums1[write] = nums2[j]
            j -= 1
        write -= 1
