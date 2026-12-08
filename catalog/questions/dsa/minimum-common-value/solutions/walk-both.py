def get_common(nums1: list[int], nums2: list[int]) -> int:
    i, j = 0, 0
    while i < len(nums1) and j < len(nums2):
        if nums1[i] == nums2[j]:
            return nums1[i]
        # Both lists only go up, so the smaller value can't match anything left in the other list.
        if nums1[i] < nums2[j]:
            i += 1
        else:
            j += 1
    return -1
