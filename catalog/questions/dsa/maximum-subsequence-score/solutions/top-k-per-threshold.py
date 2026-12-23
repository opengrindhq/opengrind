def max_score(nums1: list[int], nums2: list[int], k: int) -> int:
    n = len(nums1)
    best = 0
    for i in range(n):
        # Every position whose nums2 value is at least the limit may be chosen.
        limit = nums2[i]
        allowed = sorted((nums1[j] for j in range(n) if nums2[j] >= limit), reverse=True)
        total = sum(allowed[:k])
        score = total * limit
        # It only counts when there were k positions to choose.
        if len(allowed) >= k:
            best = max(best, score)
    return best
