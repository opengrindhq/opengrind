def max_score_after_splice(nums1: list[int], nums2: list[int]) -> int:
    total1, total2 = sum(nums1), sum(nums2)
    gain1 = gain2 = 0  # the most either sum can gain; 0 is swapping nothing
    run1 = run2 = 0    # what the open stretch adds to each sum, never below 0
    for a, b in zip(nums1, nums2):
        diff1, diff2 = b - a, a - b  # what swapping this position adds to each sum
        change1 = run1 + diff1
        change2 = run2 + diff2
        run1 = max(0, change1)  # below zero: drop the stretch and start fresh
        run2 = max(0, change2)
        gain1 = max(gain1, run1)
        gain2 = max(gain2, run2)
    score1 = total1 + gain1
    score2 = total2 + gain2
    return max(score1, score2)
