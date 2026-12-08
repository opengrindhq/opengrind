def max_non_decreasing_length(nums1: list[int], nums2: list[int]) -> int:
    # Longest run ending at this position with the value from nums1, and with the value from nums2.
    ending1 = ending2 = 1
    best = 1
    for i in range(1, len(nums1)):
        next1 = next2 = 1
        if nums1[i - 1] <= nums1[i]:
            next1 = max(next1, ending1 + 1)
        if nums2[i - 1] <= nums1[i]:
            next1 = max(next1, ending2 + 1)
        if nums1[i - 1] <= nums2[i]:
            next2 = max(next2, ending1 + 1)
        if nums2[i - 1] <= nums2[i]:
            next2 = max(next2, ending2 + 1)
        ending1, ending2 = next1, next2
        best = max(best, ending1, ending2)
    return best
