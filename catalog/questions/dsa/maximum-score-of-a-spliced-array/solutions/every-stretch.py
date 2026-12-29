def max_score_after_splice(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    total1, total2 = sum(nums1), sum(nums2)
    gain1 = gain2 = 0  # the most either sum can gain; 0 is swapping nothing
    for left in range(n):
        change1 = change2 = 0
        for right in range(left, n):
            diff1 = nums2[right] - nums1[right]  # what swapping this position adds to nums1's sum
            change1 += diff1
            change2 -= diff1
            gain1 = max(gain1, change1)
            gain2 = max(gain2, change2)
    score1 = total1 + gain1
    score2 = total2 + gain2
    return max(score1, score2)
