def find_length(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    for i in range(len(nums1)):
        for j in range(len(nums2)):
            k = 0
            while i + k < len(nums1) and j + k < len(nums2) and nums1[i + k] == nums2[j + k]:
                k += 1
            best = max(best, k)
    return best
