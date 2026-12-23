def merge(nums1, m, nums2, n):
    # From i + 1 to write, nums1 has one free slot for each value still waiting in nums2.
    i, j, write = m - 1, n - 1, m + n - 1
    while j >= 0:
        if i >= 0 and nums1[i] > nums2[j]:
            value = nums1[i]
            i -= 1
        else:
            value = nums2[j]
            j -= 1
        nums1[write] = value
        write -= 1
