def max_uncrossed_lines(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    best = 0
    for mask in range(1 << n):
        picked = [nums1[i] for i in range(n) if mask >> i & 1]
        if len(picked) <= best:
            continue
        # The picked numbers can all be joined in order exactly when they appear in nums2 in that order.
        remaining = iter(nums2)
        if all(x in remaining for x in picked):
            best = len(picked)
    return best
