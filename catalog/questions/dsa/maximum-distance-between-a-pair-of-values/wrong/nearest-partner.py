def max_distance(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: for each start index it keeps the first valid partner, the closest one, not the farthest.
    best = 0
    for i in range(len(nums1)):
        for j in range(i, len(nums2)):
            if nums1[i] <= nums2[j]:
                best = max(best, j - i)
                break
    return best
