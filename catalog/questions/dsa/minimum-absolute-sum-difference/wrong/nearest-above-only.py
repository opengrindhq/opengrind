from bisect import bisect_left

MOD = 10**9 + 7


def min_absolute_sum_diff(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: only the first value at or above each target is ever tried.
    ordered = sorted(nums1)
    total = 0
    best_drop = 0
    for a, b in zip(nums1, nums2):
        gap = abs(a - b)
        total += gap
        i = bisect_left(ordered, b)
        if i < len(ordered):
            best_drop = max(best_drop, gap - abs(ordered[i] - b))
    return (total - best_drop) % MOD
