def advantage_count(nums1, nums2):
    ranked = sorted(nums1)
    n = len(ranked)
    answer = [0] * n
    lo, hi = 0, n - 1
    # Positions from the strongest opponent down.
    for i in sorted(range(n), key=lambda i: nums2[i], reverse=True):
        if ranked[hi] > nums2[i]:
            answer[i] = ranked[hi]
            hi -= 1
        else:
            # Nothing left can beat this opponent, so spend the weakest number here.
            answer[i] = ranked[lo]
            lo += 1
    return answer
