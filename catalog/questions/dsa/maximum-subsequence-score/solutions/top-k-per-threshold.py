def max_score(nums1: list[int], nums2: list[int], k: int) -> int:
    n = len(nums1)
    best = 0
    for i in range(n):
        # Every position whose nums2 value is at least nums2[i] may be chosen, with nums2[i] as the smallest.
        eligible = sorted((nums1[j] for j in range(n) if nums2[j] >= nums2[i]), reverse=True)
        if len(eligible) >= k:
            best = max(best, sum(eligible[:k]) * nums2[i])
    return best
