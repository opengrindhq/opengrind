def advantage_count(nums1, nums2):
    ranked = sorted(nums1)
    answer = [0] * len(nums2)
    lo, hi = 0, len(ranked) - 1
    for i in sorted(range(len(nums2)), key=lambda i: nums2[i], reverse=True):
        if ranked[hi] >= nums2[i]:
            answer[i] = ranked[hi]
            hi -= 1
        else:
            answer[i] = ranked[lo]
            lo += 1
    return answer
