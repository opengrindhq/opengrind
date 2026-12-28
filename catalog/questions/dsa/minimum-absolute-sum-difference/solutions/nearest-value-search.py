MOD = 10**9 + 7


def min_absolute_sum_diff(nums1: list[int], nums2: list[int]) -> int:
    ordered = sorted(nums1)
    n = len(ordered)
    total = 0
    best_saving = 0
    for value, target in zip(nums1, nums2):
        gap = abs(value - target)
        total += gap
        # Find the first value at or above the target. lo ends at n when there is none.
        lo, hi = 0, n
        while lo < hi:
            mid = (lo + hi) // 2
            if ordered[mid] >= target:
                hi = mid
            else:
                lo = mid + 1
        # A side with no value counts as endlessly far away.
        below = ordered[lo - 1] if lo > 0 else float("-inf")
        above = ordered[lo] if lo < n else float("inf")
        below_gap = target - below
        above_gap = above - target
        nearest = min(below_gap, above_gap)
        saving = gap - nearest
        best_saving = max(best_saving, saving)
    # Take the saving off first: the remainder alone can be smaller than the saving.
    return (total - best_saving) % MOD
