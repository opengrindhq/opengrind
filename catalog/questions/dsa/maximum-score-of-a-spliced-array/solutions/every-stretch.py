def max_score_after_splice(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    total1, total2 = sum(nums1), sum(nums2)
    gain1 = gain2 = 0
    # Try every stretch: start at left, then grow it one position at a time and keep the best change to each sum.
    for left in range(n):
        change1 = change2 = 0
        for right in range(left, n):
            change1 += nums2[right] - nums1[right]
            change2 += nums1[right] - nums2[right]
            gain1 = max(gain1, change1)
            gain2 = max(gain2, change2)
    return max(total1 + gain1, total2 + gain2)
