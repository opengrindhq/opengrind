def get_common(nums1: list[int], nums2: list[int]) -> int:
    i, j = 0, 0
    while i < len(nums1) and j < len(nums2):
        a, b = nums1[i], nums2[j]
        if a == b:
            return a
        # Both lists only go up, so the smaller value can't match anything left in the other list.
        if a < b:
            i += 1
        else:
            j += 1
    return -1
