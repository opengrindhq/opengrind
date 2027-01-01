def max_distance(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    for i in range(len(nums1)):
        farthest = -1  # no partner found yet
        for j in range(i, len(nums2)):
            if nums1[i] <= nums2[j]:
                farthest = j
        distance = farthest - i
        best = max(best, distance)
    return best
