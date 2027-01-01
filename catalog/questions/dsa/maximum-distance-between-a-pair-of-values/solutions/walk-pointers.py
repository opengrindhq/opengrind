def max_distance(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    j = 0
    for i in range(len(nums1)):
        start = max(j, i)  # every value before j is big enough
        j = start
        while j < len(nums2) and nums2[j] >= nums1[i]:
            j += 1
        distance = j - 1 - i  # j stopped one past the farthest partner
        best = max(best, distance)
    return best
