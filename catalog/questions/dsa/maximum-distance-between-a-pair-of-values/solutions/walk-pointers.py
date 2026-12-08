def max_distance(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    j = 0
    for i in range(len(nums1)):
        j = max(j, i)
        while j < len(nums2) and nums2[j] >= nums1[i]:
            j += 1
        best = max(best, j - 1 - i)
    return best
